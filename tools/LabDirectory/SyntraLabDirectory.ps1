#Requires -Version 5.1

<#
.SYNOPSIS
    Fills a lab Active Directory with the people, computers and groups of several companies, and
    removes them again.

.DESCRIPTION
    Builds the directories of several companies below the top organizational units the caller
    names: one for user accounts, one for groups and, optionally, one for computers. Below each top
    there is a unit per company, below it a unit per country, named by its ISO 3166-1 code, and below
    every country the same structure. In the user tree a country holds only divisions and their
    teams, privileged accounts in three tiers, service accounts, shared mailboxes and leavers. The
    group tree adds privileged groups, servers, regulators, applications, file shares,
    distribution lists and projects; the computer tree servers by role and workstations by type.

    Every company also gets planted adversary accounts named Eve that hold privilege without the
    privileged tag, for detection tests. The companies, the units and the adversaries are settings
    at the top of the script.

    With the defaults it plans about 125,000 objects and 300,000 relationships: group memberships
    with several levels of nesting, managers, owners of groups and the primary user of every
    computer.

    The plan is derived from -Seed, so the same seed gives the same objects. Objects are written
    straight over LDAP with a bounded number of requests in flight; an object that exists already
    is left as it is, so a second run completes an interrupted one. Every object created carries
    a marker in its adminDescription attribute, which -Remove selects by.

    The script needs no PowerShell module. It calls System.DirectoryServices.Protocols directly
    over a signed and sealed bind. The planner is a PowerShell class, because a class method costs
    a fraction of a function call, which matters for a few hundred thousand objects.

    With -Remove it deletes what it created below the top units, and nothing else: only objects
    that carry its marker in adminDescription, accounts, computers and groups first, then the units
    from the deepest upwards. A unit that still holds an object somebody else put there is kept. The
    top units themselves are never removed.

    Nothing in the script belongs to a particular directory. The domain is the one of the current
    user, or the one served by -Server.

.PARAMETER UserOU
    DN - distinguished name of the existing organizational unit below which the user accounts are
    created, such as 'OU=Lab Users,DC=contoso,DC=com'.

.PARAMETER GroupOU
    DN - distinguished name of the existing organizational unit below which the groups are created,
    such as 'OU=Lab Groups,DC=contoso,DC=com'.

.PARAMETER ComputerOU
    DN - distinguished name of the existing organizational unit below which the computers are
    created, such as 'OU=Lab Computers,DC=contoso,DC=com'.
    The computers go to <ComputerOU>/<company>/<country>/Servers and Workstations. When it is left
    out, no computers are created, and neither are the groups and service accounts of servers. It
    must be a unit of its own, apart from -UserOU and -GroupOU.

.PARAMETER GroupPrefix
    Prefix every group name carries: letters, digits and hyphens, such as 'LAB-IAM'. A hyphen
    separates it from the rest of the name and is added when the prefix does not end in one, so
    'LAB-IAM' and 'LAB-IAM-' both give 'LAB-IAM-CH-DIV-HR'.

.PARAMETER PrivilegedTag
    Tag of everything privileged: an administrative account is named <tag>_<account name>, a
    privileged group <prefix><tag>-<country>-T1-<role>. ADM or PRIV, for example.

.PARAMETER EmployeeCount
    Number of employees. Externals, leavers, administrative accounts, service accounts, shared
    mailboxes, computers and groups are derived from it.

.PARAMETER Seed
    Seed of the plan. Change it to get a different population.

.PARAMETER Password
    Password given to every account. When it is left out, each account gets a random password
    that is not kept, so the accounts exist as data and nobody can sign in with them.

.PARAMETER UpnSuffix
    Suffix of user principal names, mail addresses and host names. Defaults to the DNS name of
    the domain.

.PARAMETER Server
    Domain controller to write to. Defaults to one of the domain of the current user.

.PARAMETER ThrottleLimit
    Number of requests sent before the oldest is waited for.

.PARAMETER MemberBatchSize
    Number of members added to a group with one request.

.PARAMETER PlanOnly
    Returns the plan without touching any directory.

.PARAMETER Remove
    Removes the marked objects below -UserOU, -GroupOU and -ComputerOU instead of creating them.

.EXAMPLE
    (.\SyntraLabDirectory.ps1 -PlanOnly -GroupPrefix 'LAB-').Summary

    Shows how many objects and relationships the default plan holds.

.EXAMPLE
    .\SyntraLabDirectory.ps1 -UserOU 'OU=Lab Users,DC=contoso,DC=com' -GroupOU 'OU=Lab Groups,DC=contoso,DC=com' -GroupPrefix 'LAB-' -WhatIf

    Connects, checks the top units and shows what would be created.

.EXAMPLE
    .\SyntraLabDirectory.ps1 -UserOU 'OU=Lab Users,DC=contoso,DC=com' -GroupOU 'OU=Lab Groups,DC=contoso,DC=com' -ComputerOU 'OU=Lab Computers,DC=contoso,DC=com' -GroupPrefix 'LAB-' -EmployeeCount 150000

    Creates an organisation of 150,000 employees.

.EXAMPLE
    .\SyntraLabDirectory.ps1 -Remove -UserOU 'OU=Lab Users,DC=contoso,DC=com' -GroupOU 'OU=Lab Groups,DC=contoso,DC=com' -WhatIf

    Shows how many marked objects would be removed.
#>
[CmdletBinding(SupportsShouldProcess = $true, ConfirmImpact = 'Medium', DefaultParameterSetName = 'Apply')]
param(
    [Parameter(Mandatory = $true, ParameterSetName = 'Apply', HelpMessage = 'DN of the users top OU, such as OU=Lab Users,DC=contoso,DC=com')]
    [Parameter(Mandatory = $true, ParameterSetName = 'Remove', HelpMessage = 'DN of the users top OU, such as OU=Lab Users,DC=contoso,DC=com')]
    [ValidateScript({ if ($_ -match '^(OU|CN)=[^,]+(,(OU|CN)=[^,]+)*,DC=[^,]+(,DC=[^,]+)*$') { $true } else { throw "-UserOU takes a distinguished name (DN) such as 'OU=Lab Users,DC=contoso,DC=com', not '$_'." } })]
    [string] $UserOU,

    [Parameter(Mandatory = $true, ParameterSetName = 'Apply', HelpMessage = 'DN of the groups top OU, such as OU=Lab Groups,DC=contoso,DC=com')]
    [Parameter(Mandatory = $true, ParameterSetName = 'Remove', HelpMessage = 'DN of the groups top OU, such as OU=Lab Groups,DC=contoso,DC=com')]
    [ValidateScript({ if ($_ -match '^(OU|CN)=[^,]+(,(OU|CN)=[^,]+)*,DC=[^,]+(,DC=[^,]+)*$') { $true } else { throw "-GroupOU takes a distinguished name (DN) such as 'OU=Lab Groups,DC=contoso,DC=com', not '$_'." } })]
    [string] $GroupOU,

    [Parameter(ParameterSetName = 'Apply', HelpMessage = 'DN of the computers top OU, such as OU=Lab Computers,DC=contoso,DC=com')]
    [Parameter(ParameterSetName = 'Plan')]
    [Parameter(ParameterSetName = 'Remove', HelpMessage = 'DN of the computers top OU, such as OU=Lab Computers,DC=contoso,DC=com')]
    [ValidateScript({ if ($_ -match '^(OU|CN)=[^,]+(,(OU|CN)=[^,]+)*,DC=[^,]+(,DC=[^,]+)*$') { $true } else { throw "-ComputerOU takes a distinguished name (DN) such as 'OU=Lab Computers,DC=contoso,DC=com', not '$_'." } })]
    [string] $ComputerOU,

    [Parameter(Mandatory = $true, ParameterSetName = 'Apply', HelpMessage = 'Prefix of every group name, such as LAB or LAB-IAM; a hyphen is added')]
    [Parameter(Mandatory = $true, ParameterSetName = 'Plan', HelpMessage = 'Prefix of every group name, such as LAB or LAB-IAM; a hyphen is added')]
    [ValidateScript({ if ($_ -match '^[A-Za-z0-9][A-Za-z0-9-]{0,19}$') { $true } else { throw "-GroupPrefix takes letters, digits and hyphens, at most 20, such as 'LAB-IAM', not '$_'." } })]
    [string] $GroupPrefix,

    [ValidatePattern('^[A-Za-z]{2,5}$')]
    [string] $PrivilegedTag = 'ADM',

    [ValidateRange(1000, 1000000)]
    [int] $EmployeeCount = 50000,

    [int] $Seed = 20261201,

    [Parameter(ParameterSetName = 'Apply')]
    [System.Security.SecureString] $Password,

    [string] $UpnSuffix,

    [Parameter(ParameterSetName = 'Apply')]
    [Parameter(ParameterSetName = 'Remove')]
    [string] $Server,

    [Parameter(ParameterSetName = 'Apply')]
    [Parameter(ParameterSetName = 'Remove')]
    [ValidateRange(1, 64)]
    [int] $ThrottleLimit = 16,

    [Parameter(ParameterSetName = 'Apply')]
    [ValidateRange(1, 1500)]
    [int] $MemberBatchSize = 500,

    [Parameter(Mandatory = $true, ParameterSetName = 'Plan')]
    [switch] $PlanOnly,

    [Parameter(Mandatory = $true, ParameterSetName = 'Remove')]
    [switch] $Remove
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'

#region Settings

$Catalog = @{}

# The companies the directory holds. Each gets a unit of its own above its countries in the user,
# group and computer trees. Code names the unit and starts the names of its groups; Tag (two
# letters) goes into account and computer names; Weight is its share of -EmployeeCount;
# Divisions are codes from $Catalog.Divisions. The first company is the main one: it runs the
# applications, and its staff work in functions the regulators of its countries supervise.
# LegalEntity is the company attribute of its accounts; left out, the main company takes the
# legal entity of each country.
$Catalog.Companies = @(
    @{ Code = 'CONTOSO'; Tag = 'CO'; Name = 'Contoso Group'; Weight = 90; Countries = @('CH', 'US', 'GB', 'DE', 'PL', 'IN', 'SG'); Divisions = @('HR', 'IT', 'FIN', 'RSK', 'CMP', 'LEG', 'OPS', 'WM', 'SAL', 'MKT', 'PRC', 'FAC') },
    @{ Code = 'FINMA'; Tag = 'FI'; Name = 'FINMA'; LegalEntity = 'FINMA'; Weight = 4; Countries = @('CH'); Divisions = @('HR', 'IT', 'FIN', 'LEG', 'SUP') },
    @{ Code = 'GOV'; Tag = 'GV'; Name = 'Government Services'; LegalEntity = 'Government Services'; Weight = 6; Countries = @('CH', 'US'); Divisions = @('HR', 'IT', 'FIN', 'LEG', 'FAC', 'PUB') }
)

# The units below every company and country. Change a Name to rename the unit everywhere; the
# description is written into the unit. Below a country in the user tree there are only Divisions,
# Privileged, Service Accounts, Shared Mailboxes and Leavers.
$Catalog.Layout = @{
    Divisions = @{ Name = 'Divisions'; Description = 'Divisions and their teams, employees and externals.' }
    Privileged = @{ Name = 'Privileged'; Description = 'Privileged accounts and groups, kept apart from everyday ones.' }
    Tiers = @(
        @{ Name = 'Tier 0'; Description = 'Control of the directory and of the systems it trusts.' },
        @{ Name = 'Tier 1'; Description = 'Administration of servers and applications.' },
        @{ Name = 'Tier 2'; Description = 'Administration of workstations and the service desk.' }
    )
    ServiceAccounts = @{ Name = 'Service Accounts'; Description = 'Accounts that run services and scheduled jobs.' }
    SharedMailboxes = @{ Name = 'Shared Mailboxes'; Description = 'Accounts behind shared mailboxes. Nobody signs in with them.' }
    Leavers = @{ Name = 'Leavers'; Description = 'Disabled accounts of people who have left.' }
    Servers = @{ Name = 'Servers'; Description = 'Server computers by role.' }
    Workstations = @{ Name = 'Workstations'; Description = 'Workstations by type.' }
    Laptops = @{ Name = 'Laptops'; Description = 'Laptops.' }
    Desktops = @{ Name = 'Desktops'; Description = 'Desktops.' }
    VirtualDesktops = @{ Name = 'Virtual Desktops'; Description = 'Virtual desktops.' }
    Regulators = @{ Name = 'Regulators'; Description = 'Groups of the staff, key function holders and auditors the regulators of the country supervise.' }
    Applications = @{ Name = 'Applications'; Description = 'Access to applications.' }
    FileShares = @{ Name = 'File Shares'; Description = 'Access to file shares.' }
    DistributionLists = @{ Name = 'Distribution Lists'; Description = 'Mail distribution lists.' }
    Projects = @{ Name = 'Projects'; Description = 'Project teams.' }
    Global = @{ Name = 'Global'; Description = 'Groups that span every country of the company.' }
}
$Catalog.Countries = @(
    @{
        Code = 'CH'; Name = 'Switzerland'; Number = 756; Company = 'Contoso AG'; Weight = 22; NameStyle = 'SurnameComma'; GermanFold = $true; FeminineSurnames = $false
        Regulators = @('FINMA'); Focus = @{ WM = 2.5; CMP = 1.5; RSK = 1.5 }
        Sites = @(@{ Code = 'ZRH'; City = 'Zurich'; Weight = 55 }, @{ Code = 'GVA'; City = 'Geneva'; Weight = 20 }, @{ Code = 'BSL'; City = 'Basel'; Weight = 15 }, @{ Code = 'LUG'; City = 'Lugano'; Weight = 10 })
        Male = @('Lukas', 'Noah', 'Leon', 'Elias', 'Luca', 'Matteo', 'Nico', 'Jonas', 'Reto', 'Urs', 'Beat', 'Marco', 'Stefan', 'Thomas', 'Daniel', 'Mathieu', 'Jérôme', 'Fabio', 'Gian', 'Adrian', 'Patrick', 'Simon', 'Samuel', 'Raphael', 'Dominik')
        Female = @('Laura', 'Lea', 'Sara', 'Mia', 'Emma', 'Lena', 'Anna', 'Chiara', 'Giulia', 'Céline', 'Léa', 'Andrea', 'Daniela', 'Corinne', 'Nicole', 'Sandra', 'Manuela', 'Sabrina', 'Martina', 'Nadine', 'Fabienne', 'Aline', 'Seraina', 'Ursula', 'Esther')
        Surnames = @('Müller', 'Meier', 'Schmid', 'Keller', 'Weber', 'Huber', 'Schneider', 'Meyer', 'Steiner', 'Fischer', 'Gerber', 'Brunner', 'Baumann', 'Frei', 'Zimmermann', 'Moser', 'Widmer', 'Wyss', 'Graf', 'Roth', 'Rossi', 'Bernasconi', 'Favre', 'Rochat', 'Bonvin', 'Zürcher', 'Bühler', 'Lüthi', 'Bachmann', 'Kälin', 'Gisler', 'Studer', 'Ammann', 'Suter', 'Hofstetter', 'Vogt', 'Egli', 'Schärer', 'Rüegg', 'Fässler')
    },
    @{
        Code = 'US'; Name = 'United States'; Number = 840; Company = 'Contoso Inc.'; Weight = 18; NameStyle = 'GivenSurname'; GermanFold = $false; FeminineSurnames = $false
        Regulators = @('SEC'); Focus = @{ SAL = 2; WM = 1.5 }
        Sites = @(@{ Code = 'NYC'; City = 'New York'; Weight = 45 }, @{ Code = 'CHI'; City = 'Chicago'; Weight = 20 }, @{ Code = 'SFO'; City = 'San Francisco'; Weight = 20 }, @{ Code = 'WAS'; City = 'Washington'; Weight = 15 })
        Male = @('James', 'Michael', 'Robert', 'David', 'John', 'William', 'Christopher', 'Daniel', 'Matthew', 'Anthony', 'Tyler', 'Brandon', 'Kevin', 'Brian', 'Jamal', 'DeShawn', 'Carlos', 'José', 'Luis', 'Hyun-woo', 'Wei', 'Ethan', 'Mason', 'Logan', 'Ryan')
        Female = @('Jennifer', 'Mary', 'Patricia', 'Linda', 'Elizabeth', 'Ashley', 'Megan', 'Jessica', 'Emily', 'Hannah', 'Sarah', 'Lauren', 'Brittany', 'Kayla', 'Maria', 'Ana', 'Sofia', 'Priya', 'Mei', 'Aaliyah', 'Olivia', 'Madison', 'Abigail', 'Chloe', 'Grace')
        Surnames = @('Smith', 'Johnson', 'Williams', 'Brown', 'Jones', 'Garcia', 'Miller', 'Davis', 'Rodriguez', 'Martinez', 'Hernandez', 'Lopez', 'Wilson', 'Anderson', 'Thomas', 'Taylor', 'Moore', 'Jackson', 'Martin', 'Lee', 'Thompson', 'White', 'Harris', 'Clark', 'Lewis', 'Robinson', 'Walker', 'Young', "O'Connor", 'Nguyen', 'Kim', 'Patel', 'Washington', 'Rivera', 'Cohen', 'Murphy', 'Sullivan', 'Russo', 'Dubois', 'Kowalczyk')
    },
    @{
        Code = 'GB'; Name = 'United Kingdom'; Number = 826; Company = 'Contoso Ltd'; Weight = 12; NameStyle = 'GivenSurname'; GermanFold = $false; FeminineSurnames = $false
        Regulators = @('FCA'); Focus = @{ SAL = 1.5; RSK = 1.5 }
        Sites = @(@{ Code = 'LON'; City = 'London'; Weight = 70 }, @{ Code = 'EDI'; City = 'Edinburgh'; Weight = 15 }, @{ Code = 'MAN'; City = 'Manchester'; Weight = 15 })
        Male = @('Oliver', 'George', 'Harry', 'Jack', 'Charlie', 'Thomas', 'Freddie', 'Alfie', 'Arthur', 'Rhys', 'Gareth', 'Callum', 'Owen', 'Hamish', 'Rajesh', 'Imran', 'Kwame', 'Liam', 'Niall', 'Euan', 'Edward', 'Henry', 'William', 'Samuel', 'Joseph')
        Female = @('Olivia', 'Amelia', 'Isla', 'Ava', 'Emily', 'Sophie', 'Grace', 'Siobhan', 'Niamh', 'Fiona', 'Eilidh', 'Aisha', 'Priya', 'Charlotte', 'Poppy', 'Rosie', 'Imogen', 'Harriet', 'Bethan', 'Cerys', 'Megan', 'Jessica', 'Lucy', 'Hannah', 'Zara')
        Surnames = @('Smith', 'Jones', 'Taylor', 'Brown', 'Williams', 'Wilson', 'Johnson', 'Davies', 'Robinson', 'Wright', 'Thompson', 'Evans', 'Walker', 'White', 'Roberts', 'Green', 'Hall', 'Wood', 'Jackson', 'Clarke', 'Patel', 'Khan', 'McDonald', "O'Neill", 'Campbell', 'Hughes', 'Edwards', 'Morgan', 'Price', 'MacLeod', 'Fraser', 'Okonkwo', 'Ahmed', 'Begum', 'Shah')
    },
    @{
        Code = 'DE'; Name = 'Germany'; Number = 276; Company = 'Contoso GmbH'; Weight = 10; NameStyle = 'SurnameComma'; GermanFold = $true; FeminineSurnames = $false
        Regulators = @('BaFin'); Focus = @{ OPS = 1.5; CMP = 1.3 }
        Sites = @(@{ Code = 'FRA'; City = 'Frankfurt'; Weight = 50 }, @{ Code = 'MUC'; City = 'Munich'; Weight = 20 }, @{ Code = 'BER'; City = 'Berlin'; Weight = 20 }, @{ Code = 'HAM'; City = 'Hamburg'; Weight = 10 })
        Male = @('Maximilian', 'Alexander', 'Paul', 'Felix', 'Jonas', 'Leon', 'Lukas', 'Jürgen', 'Uwe', 'Dieter', 'Jörg', 'Günther', 'Björn', 'Ömer', 'Mehmet', 'Florian', 'Tobias', 'Sebastian', 'Matthias', 'Stefan', 'Andreas', 'Michael', 'Markus', 'Christian', 'Torsten')
        Female = @('Sophie', 'Marie', 'Hannah', 'Emilia', 'Lina', 'Mia', 'Johanna', 'Katharina', 'Sabine', 'Birgit', 'Ursula', 'Petra', 'Monika', 'Anja', 'Kerstin', 'Susanne', 'Ayşe', 'Elif', 'Franziska', 'Julia', 'Laura', 'Lisa', 'Nina', 'Sarah', 'Jana')
        Surnames = @('Müller', 'Schmidt', 'Schneider', 'Fischer', 'Weber', 'Meyer', 'Wagner', 'Becker', 'Schulz', 'Hoffmann', 'Schäfer', 'Koch', 'Bauer', 'Richter', 'Klein', 'Wolf', 'Schröder', 'Neumann', 'Schwarz', 'Zimmermann', 'Braun', 'Krüger', 'Hofmann', 'Hartmann', 'Lange', 'Yılmaz', 'Öztürk', 'Weiß', 'Groß', 'Köhler', 'Jäger', 'Böhm', 'von Berg', 'Kaya', 'Nowak')
    },
    @{
        Code = 'PL'; Name = 'Poland'; Number = 616; Company = 'Contoso Sp. z o.o.'; Weight = 14; NameStyle = 'GivenSurname'; GermanFold = $false; FeminineSurnames = $true
        Regulators = @('KNF'); Focus = @{ FIN = 3; HR = 2.5; OPS = 2; IT = 1.5 }
        Sites = @(@{ Code = 'WAW'; City = 'Warsaw'; Weight = 50 }, @{ Code = 'KRK'; City = 'Kraków'; Weight = 30 }, @{ Code = 'WRO'; City = 'Wrocław'; Weight = 20 })
        Male = @('Jakub', 'Kacper', 'Szymon', 'Filip', 'Jan', 'Antoni', 'Wojciech', 'Łukasz', 'Paweł', 'Michał', 'Krzysztof', 'Piotr', 'Tomasz', 'Marcin', 'Mateusz', 'Grzegorz', 'Bartosz', 'Adam', 'Rafał', 'Dawid', 'Kamil', 'Sebastian', 'Damian', 'Maciej', 'Przemysław')
        Female = @('Zuzanna', 'Julia', 'Maja', 'Zofia', 'Hanna', 'Lena', 'Agnieszka', 'Małgorzata', 'Katarzyna', 'Anna', 'Magdalena', 'Joanna', 'Monika', 'Ewa', 'Barbara', 'Aleksandra', 'Natalia', 'Karolina', 'Paulina', 'Justyna', 'Dorota', 'Beata', 'Iwona', 'Marta', 'Weronika')
        Surnames = @('Nowak', 'Kowalski', 'Wiśniewski', 'Wójcik', 'Kowalczyk', 'Kamiński', 'Lewandowski', 'Zieliński', 'Szymański', 'Woźniak', 'Dąbrowski', 'Kozłowski', 'Jankowski', 'Mazur', 'Kwiatkowski', 'Krawczyk', 'Piotrowski', 'Grabowski', 'Nowakowski', 'Pawłowski', 'Michalski', 'Adamczyk', 'Dudek', 'Zając', 'Wieczorek', 'Jabłoński', 'Król', 'Majewski', 'Olszewski', 'Stępień')
    },
    @{
        Code = 'IN'; Name = 'India'; Number = 356; Company = 'Contoso Private Limited'; Weight = 12; NameStyle = 'GivenSurname'; GermanFold = $false; FeminineSurnames = $false
        Regulators = @('RBI'); Focus = @{ IT = 5; OPS = 2.5 }
        Sites = @(@{ Code = 'BLR'; City = 'Bengaluru'; Weight = 50 }, @{ Code = 'PNQ'; City = 'Pune'; Weight = 30 }, @{ Code = 'HYD'; City = 'Hyderabad'; Weight = 20 })
        Male = @('Aarav', 'Vivaan', 'Aditya', 'Arjun', 'Rohan', 'Rahul', 'Sanjay', 'Vikram', 'Anil', 'Suresh', 'Rajesh', 'Karthik', 'Venkatesh', 'Srinivas', 'Arun', 'Deepak', 'Manish', 'Nikhil', 'Pranav', 'Siddharth', 'Abhishek', 'Gaurav', 'Harish', 'Mohammed', 'Imran')
        Female = @('Priya', 'Ananya', 'Diya', 'Isha', 'Kavya', 'Neha', 'Pooja', 'Shreya', 'Lakshmi', 'Meera', 'Divya', 'Swati', 'Anjali', 'Deepika', 'Sneha', 'Aishwarya', 'Bhavana', 'Revathi', 'Sowmya', 'Nandini', 'Farah', 'Ayesha', 'Tanvi', 'Ritu', 'Sunita')
        Surnames = @('Sharma', 'Verma', 'Gupta', 'Singh', 'Kumar', 'Patel', 'Reddy', 'Rao', 'Nair', 'Iyer', 'Menon', 'Das', 'Chatterjee', 'Banerjee', 'Mukherjee', 'Joshi', 'Kulkarni', 'Deshpande', 'Pillai', 'Krishnan', 'Subramanian', 'Venkataraman', 'Agarwal', 'Bhat', 'Hegde', 'Shetty', 'Naidu', 'Chowdhury', 'Khan', 'Fernandes')
    },
    @{
        Code = 'SG'; Name = 'Singapore'; Number = 702; Company = 'Contoso Pte. Ltd.'; Weight = 6; NameStyle = 'SurnameFirst'; GermanFold = $false; FeminineSurnames = $false
        Regulators = @('MAS'); Focus = @{ WM = 2; SAL = 1.5 }
        Sites = @(@{ Code = 'SIN'; City = 'Singapore'; Weight = 100 })
        Male = @('Wei Ming', 'Jun Jie', 'Zhi Hao', 'Kai Wen', 'Jia Le', 'Faiz', 'Arun', 'Rajan', 'Ryan', 'Daniel', 'Marcus', 'Benjamin', 'Darren', 'Kelvin', 'Jonathan', 'Hafiz', 'Syed', 'Vincent', 'Bryan', 'Gabriel')
        Female = @('Hui Min', 'Xin Yi', 'Jia Hui', 'Shu Fen', 'Mei Ling', 'Siti', 'Nurul', 'Kavitha', 'Priya', 'Rachel', 'Michelle', 'Jasmine', 'Cheryl', 'Felicia', 'Grace', 'Joanne', 'Charmaine', 'Amanda', 'Vanessa', 'Clara')
        Surnames = @('Tan', 'Lim', 'Lee', 'Ng', 'Ong', 'Wong', 'Goh', 'Chua', 'Chan', 'Koh', 'Teo', 'Ang', 'Yeo', 'Tay', 'Ho', 'Abdullah', 'Rahman', 'Kumar', 'Pillai', 'Low', 'Sim', 'Foo', 'Chong', 'Leong', 'Toh')
    }
)

$Catalog.Regulators = @{
    FINMA = 'Staff in functions supervised by the Swiss Financial Market Supervisory Authority.'
    SEC = 'Staff in functions supervised by the U.S. Securities and Exchange Commission.'
    FCA = 'Staff in functions supervised by the UK Financial Conduct Authority.'
    BaFin = 'Staff in functions supervised by the German Federal Financial Supervisory Authority.'
    KNF = 'Staff in functions supervised by the Polish Financial Supervision Authority.'
    RBI = 'Staff in functions supervised by the Reserve Bank of India.'
    MAS = 'Staff in functions supervised by the Monetary Authority of Singapore.'
}

$Catalog.RegulatedDivisions = @('WM', 'OPS', 'CMP', 'RSK', 'FIN', 'SAL')

$Catalog.Divisions = @(
    @{ Code = 'EXE'; Name = 'Executive Office'; Weight = 0; Teams = @('Board Office') },
    @{ Code = 'HR'; Name = 'Human Resources'; Weight = 4; Teams = @('Recruiting', 'Payroll', 'Talent Development', 'HR Business Partners') },
    @{ Code = 'IT'; Name = 'Information Technology'; Weight = 12; Teams = @('Service Desk', 'Infrastructure', 'Network', 'Application Development', 'Data Platform', 'IT Security') },
    @{ Code = 'FIN'; Name = 'Finance'; Weight = 7; Teams = @('Accounting', 'Treasury', 'Controlling', 'Tax') },
    @{ Code = 'RSK'; Name = 'Risk Management'; Weight = 5; Teams = @('Credit Risk', 'Market Risk', 'Operational Risk') },
    @{ Code = 'CMP'; Name = 'Compliance'; Weight = 4; Teams = @('Anti Money Laundering', 'Regulatory Reporting', 'Surveillance') },
    @{ Code = 'LEG'; Name = 'Legal'; Weight = 2; Teams = @('Corporate Legal', 'Contracts') },
    @{ Code = 'OPS'; Name = 'Operations'; Weight = 14; Teams = @('Payments', 'Settlement', 'Client Onboarding', 'Custody') },
    @{ Code = 'WM'; Name = 'Wealth Management'; Weight = 14; Teams = @('Private Banking', 'Investment Advisory', 'Portfolio Management') },
    @{ Code = 'SAL'; Name = 'Sales'; Weight = 10; Teams = @('Corporate Clients', 'Institutional Clients', 'Retail Clients') },
    @{ Code = 'MKT'; Name = 'Marketing'; Weight = 3; Teams = @('Digital', 'Brand', 'Events') },
    @{ Code = 'PRC'; Name = 'Procurement'; Weight = 2; Teams = @('Strategic Sourcing', 'Vendor Management') },
    @{ Code = 'FAC'; Name = 'Facilities'; Weight = 3; Teams = @('Workplace', 'Security Services', 'Reception') },
    @{ Code = 'SUP'; Name = 'Supervision'; Weight = 20; Teams = @('Banks', 'Insurers', 'Markets', 'Enforcement') },
    @{ Code = 'PUB'; Name = 'Public Services'; Weight = 20; Teams = @('Citizen Services', 'Policy', 'Registers') }
)

$Catalog.Executives = @(
    @{ Code = 'CEO'; Title = 'Chief Executive Officer' },
    @{ Code = 'CFO'; Title = 'Chief Financial Officer' },
    @{ Code = 'CRO'; Title = 'Chief Risk Officer' },
    @{ Code = 'CIO'; Title = 'Chief Information Officer' },
    @{ Code = 'COO'; Title = 'Chief Operating Officer' },
    @{ Code = 'CHRO'; Title = 'Chief Human Resources Officer' },
    @{ Code = 'GC'; Title = 'General Counsel' },
    @{ Code = 'CCO'; Title = 'Chief Compliance Officer' }
)

$Catalog.DivisionExecutive = @{ HR = 'CHRO'; IT = 'CIO'; FIN = 'CFO'; RSK = 'CRO'; CMP = 'CCO'; LEG = 'GC'; OPS = 'COO'; WM = 'CEO'; SAL = 'CEO'; MKT = 'CEO'; PRC = 'COO'; FAC = 'COO'; SUP = 'CEO'; PUB = 'COO' }

$Catalog.TeamTitles = @{
    'Application Development' = @('Software Engineer', 'Senior Software Engineer', 'Solution Architect', 'Test Engineer')
    'Data Platform' = @('Data Engineer', 'Data Scientist', 'BI Developer')
    'Infrastructure' = @('System Engineer', 'Cloud Engineer', 'Storage Engineer')
    'Network' = @('Network Engineer', 'Senior Network Engineer')
    'IT Security' = @('Security Analyst', 'Security Engineer', 'Identity Engineer')
    'Service Desk' = @('Service Desk Analyst', 'Desktop Support Technician')
    'Private Banking' = @('Client Advisor', 'Senior Client Advisor', 'Assistant Client Advisor')
    'Investment Advisory' = @('Investment Advisor', 'Investment Analyst')
    'Portfolio Management' = @('Portfolio Manager', 'Portfolio Analyst')
    'Corporate Legal' = @('Legal Counsel', 'Paralegal')
    'Contracts' = @('Contract Manager', 'Paralegal')
    'Recruiting' = @('Recruiter', 'Talent Sourcer')
    'Payroll' = @('Payroll Specialist', 'Payroll Analyst')
    'Accounting' = @('Accountant', 'Senior Accountant')
    'Treasury' = @('Treasury Analyst', 'Treasury Specialist')
    'Anti Money Laundering' = @('AML Analyst', 'AML Investigator')
    'Reception' = @('Receptionist', 'Office Assistant')
    'Board Office' = @('Executive Assistant', 'Chief of Staff')
}

$Catalog.Applications = @(
    @{ Name = 'Ledger'; Division = 'FIN'; Home = 'CH' }, @{ Name = 'Payroll'; Division = 'HR'; Home = 'PL' },
    @{ Name = 'CoreBanking'; Division = 'OPS'; Home = 'CH' }, @{ Name = 'PaymentHub'; Division = 'OPS'; Home = 'CH' },
    @{ Name = 'TradeCapture'; Division = 'WM'; Home = 'GB' }, @{ Name = 'RiskEngine'; Division = 'RSK'; Home = 'GB' },
    @{ Name = 'ClientPortal'; Division = 'SAL'; Home = 'US' }, @{ Name = 'CRM'; Division = 'SAL'; Home = 'US' },
    @{ Name = 'DataWarehouse'; Division = 'IT'; Home = 'IN' }, @{ Name = 'Reporting'; Division = 'FIN'; Home = 'PL' },
    @{ Name = 'DocumentArchive'; Division = 'LEG'; Home = 'CH' }, @{ Name = 'Ticketing'; Division = 'IT'; Home = 'IN' },
    @{ Name = 'Wiki'; Division = 'IT'; Home = 'IN' }, @{ Name = 'SourceControl'; Division = 'IT'; Home = 'IN' },
    @{ Name = 'BuildPipeline'; Division = 'IT'; Home = 'IN' }, @{ Name = 'Monitoring'; Division = 'IT'; Home = 'IN' },
    @{ Name = 'SecretVault'; Division = 'IT'; Home = 'CH' }, @{ Name = 'IdentityPortal'; Division = 'IT'; Home = 'CH' },
    @{ Name = 'FirewallManager'; Division = 'IT'; Home = 'CH' }, @{ Name = 'BackupConsole'; Division = 'IT'; Home = 'CH' },
    @{ Name = 'HRPortal'; Division = 'HR'; Home = 'PL' }, @{ Name = 'ExpenseTool'; Division = 'FIN'; Home = 'PL' },
    @{ Name = 'Telephony'; Division = 'FAC'; Home = 'DE' }, @{ Name = 'AssetRegister'; Division = 'FAC'; Home = 'DE' },
    @{ Name = 'AMLScreening'; Division = 'CMP'; Home = 'CH' }, @{ Name = 'KYC'; Division = 'CMP'; Home = 'CH' },
    @{ Name = 'Custody'; Division = 'OPS'; Home = 'CH' }, @{ Name = 'Settlement'; Division = 'OPS'; Home = 'DE' },
    @{ Name = 'PortfolioManager'; Division = 'WM'; Home = 'CH' }, @{ Name = 'Collaboration'; Division = 'IT'; Home = 'US' },
    @{ Name = 'Mail'; Division = 'IT'; Home = 'US' }, @{ Name = 'Intranet'; Division = 'MKT'; Home = 'GB' },
    @{ Name = 'EventPlanner'; Division = 'MKT'; Home = 'GB' }, @{ Name = 'ProcurementSuite'; Division = 'PRC'; Home = 'PL' },
    @{ Name = 'ContractManager'; Division = 'LEG'; Home = 'DE' }, @{ Name = 'Surveillance'; Division = 'CMP'; Home = 'SG' }
)

$Catalog.ServerRoles = @(
    @{ Code = 'APP'; Unit = 'Application'; Description = 'Application server'; Weight = 30; HasApplication = $true; TierZero = $false; AdminGroup = 'T1-ApplicationServerAdmins' },
    @{ Code = 'SQL'; Unit = 'Database'; Description = 'SQL Server'; Weight = 15; HasApplication = $true; TierZero = $false; AdminGroup = 'T1-DatabaseAdmins' },
    @{ Code = 'WEB'; Unit = 'Web'; Description = 'Web server'; Weight = 20; HasApplication = $true; TierZero = $false; AdminGroup = 'T1-WebServerAdmins' },
    @{ Code = 'FIL'; Unit = 'File'; Description = 'File server'; Weight = 10; HasApplication = $false; TierZero = $false; AdminGroup = 'T1-FileServerAdmins' },
    @{ Code = 'VDH'; Unit = 'Virtual Desktop Hosts'; Description = 'Virtual desktop host'; Weight = 15; HasApplication = $false; TierZero = $false; AdminGroup = 'T1-VirtualDesktopAdmins' },
    @{ Code = 'BKP'; Unit = 'Backup'; Description = 'Backup server'; Weight = 5; HasApplication = $false; TierZero = $false; AdminGroup = 'T1-BackupOperators' }
)

$Catalog.TierZeroServers = @(
    @{ Code = 'PKI'; Unit = 'Tier 0'; Description = 'Issuing certification authority'; Weight = 0; HasApplication = $false; TierZero = $true; AdminGroup = 'T0-ServerAdmins' },
    @{ Code = 'PAW'; Unit = 'Tier 0'; Description = 'Privileged access workstation host'; Weight = 0; HasApplication = $false; TierZero = $true; AdminGroup = 'T0-ServerAdmins' }
)

$Catalog.PrivilegedGroups = @(
    @{ Name = 'T0-DirectoryAdmins'; Tier = 0; Display = 'Directory Administrators'; Description = 'Administers the directory and its domain controllers.' },
    @{ Name = 'T0-ServerAdmins'; Tier = 0; Display = 'Tier 0 Server Administrators'; Description = 'Administers certification authorities and privileged access workstation hosts.' },
    @{ Name = 'T0-PKIAdmins'; Tier = 0; Display = 'PKI Administrators'; Description = 'Manages certificate templates and issuing authorities.' },
    @{ Name = 'T0-BreakGlass'; Tier = 0; Display = 'Break Glass'; Description = 'Emergency access. Every sign-in raises an alert.' },
    @{ Name = 'T1-ApplicationServerAdmins'; Tier = 1; Display = 'Application Server Administrators'; Description = 'Local administrator on application servers.' },
    @{ Name = 'T1-DatabaseAdmins'; Tier = 1; Display = 'Database Administrators'; Description = 'Administers SQL Server instances.' },
    @{ Name = 'T1-WebServerAdmins'; Tier = 1; Display = 'Web Server Administrators'; Description = 'Local administrator on web servers.' },
    @{ Name = 'T1-FileServerAdmins'; Tier = 1; Display = 'File Server Administrators'; Description = 'Local administrator on file servers.' },
    @{ Name = 'T1-VirtualDesktopAdmins'; Tier = 1; Display = 'Virtual Desktop Administrators'; Description = 'Administers virtual desktop hosts and images.' },
    @{ Name = 'T1-BackupOperators'; Tier = 1; Display = 'Backup Operators'; Description = 'Runs and restores backups.' },
    @{ Name = 'T1-VirtualizationAdmins'; Tier = 1; Display = 'Virtualization Administrators'; Description = 'Administers hypervisors and their storage.' },
    @{ Name = 'T2-WorkstationAdmins'; Tier = 2; Display = 'Workstation Administrators'; Description = 'Local administrator on workstations.' },
    @{ Name = 'T2-ServiceDesk'; Tier = 2; Display = 'Service Desk'; Description = 'Resets passwords and unlocks accounts.' },
    @{ Name = 'T2-LAPSReaders'; Tier = 2; Display = 'Local Administrator Password Readers'; Description = 'Reads the local administrator password of workstations.' }
)

$Catalog.TierOneByTeam = @{
    'Infrastructure' = @('T1-ApplicationServerAdmins', 'T1-FileServerAdmins', 'T1-VirtualDesktopAdmins', 'T1-BackupOperators', 'T1-VirtualizationAdmins')
    'Network' = @('T1-WebServerAdmins', 'T1-VirtualizationAdmins')
    'Data Platform' = @('T1-DatabaseAdmins')
    'Application Development' = @('T1-ApplicationServerAdmins', 'T1-WebServerAdmins')
    'IT Security' = @('T1-ApplicationServerAdmins', 'T1-DatabaseAdmins', 'T1-WebServerAdmins', 'T1-FileServerAdmins')
}

$Catalog.Vendors = @('Fabrikam', 'Northwind Traders', 'Adatum Corporation', 'Litware Inc.', 'Tailspin Toys', 'Wingtip Toys', 'Proseware', 'Fourth Coffee', 'Alpine Ski House', 'Margie''s Travel')

$Catalog.ProjectNames = @(
    'Aurora', 'Borealis', 'Cascade', 'Dynamo', 'Eclipse', 'Falcon', 'Glacier', 'Horizon', 'Icarus', 'Juniper',
    'Kestrel', 'Lighthouse', 'Meridian', 'Nimbus', 'Orion', 'Pioneer', 'Quasar', 'Rainier', 'Summit', 'Tundra',
    'Umbra', 'Vertex', 'Wayfarer', 'Xenon', 'Yonder', 'Zephyr', 'Atlas', 'Beacon', 'Compass', 'Delta'
)

# Adversary accounts named Eve, planted in the headquarters of every company for detection tests:
# accounts without the privileged tag that hold privilege anyway. Placement is Team (an ordinary
# employee), Leavers (left, still enabled) or ServiceAccounts (password never expires); Group is
# a privileged group of $Catalog.PrivilegedGroups; Via is Direct, or Project for membership through
# a project group nested into the privileged group. The plan lists them under Adversaries.
$Catalog.Adversaries = @(
    @{ Placement = 'Team'; Group = 'T0-DirectoryAdmins'; Via = 'Direct' },
    @{ Placement = 'Leavers'; Group = 'T1-DatabaseAdmins'; Via = 'Direct' },
    @{ Placement = 'ServiceAccounts'; Group = 'T0-ServerAdmins'; Via = 'Direct' },
    @{ Placement = 'Team'; Group = 'T1-ApplicationServerAdmins'; Via = 'Project' }
)

$Catalog.SpecialMailboxes = @(
    @{ Name = 'Finance, Shared Mailbox'; Sam = 'finshared' },
    @{ Name = 'R&D Lab + Workshop'; Sam = 'rndlab' },
    @{ Name = 'Reception "Front Desk"'; Sam = 'frontdesk' },
    @{ Name = 'Support <Tier 1>'; Sam = 'support1' },
    @{ Name = 'Legal; Contracts'; Sam = 'contracts' },
    @{ Name = '#Announcements'; Sam = 'announce' },
    @{ Name = 'Payroll = Salaries'; Sam = 'salaries' },
    @{ Name = 'Procurement \ Orders'; Sam = 'orders' }
)


#endregion

#region Model

class LabUnit {
    [string] $Dn
    [string] $Name
    [string] $Description
    [int] $Depth
}

class LabAccount {
    [string] $Kind
    [string] $Dn
    [string] $Sam
    [string] $DisplayName
    [string] $GivenName
    [string] $Surname
    [string] $Description
    [string] $Title
    [string] $Department
    [string] $Company
    [string] $Country
    [string] $City
    [string] $EmployeeId
    [string] $EmployeeType
    [bool] $Enabled = $true
    [bool] $PasswordNeverExpires
    [long] $AccountExpires
    [string] $ManagerDn
    [bool] $IsComputer
    [string] $OperatingSystem
    [string] $OperatingSystemVersion
    [string] $ManagedByDn
    [string] $Role
    [string] $DivisionCode
    [string] $Team
    [string] $SiteCode
    [string] $Regulator
    [string] $AdminTier
    [string] $Application
    [string] $CompanyCode
}

class LabGroup {
    [string] $Kind
    [string] $Dn
    [string] $Sam
    [string] $DisplayName
    [string] $Description
    [string] $Scope
    [string] $Category = 'Security'
    [string] $ManagedByDn
    [string] $Mail
    [System.Collections.Generic.List[string]] $Members = [System.Collections.Generic.List[string]]::new()
    hidden [System.Collections.Generic.HashSet[string]] $MemberSet = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

    [void] AddMember([string] $dn) {
        if ($dn -and $this.MemberSet.Add($dn)) { $this.Members.Add($dn) }
    }

    [void] AddMembers([System.Collections.IEnumerable] $items) {
        foreach ($item in $items) {
            if ($item -is [string]) { $this.AddMember($item) } else { $this.AddMember($item.Dn) }
        }
    }
}

#endregion

#region Plan

class LabPlanner {
    [hashtable] $Options
    [hashtable] $Catalog
    [System.Collections.Generic.List[LabUnit]] $Units = [System.Collections.Generic.List[LabUnit]]::new()
    [System.Collections.Generic.List[LabAccount]] $Accounts = [System.Collections.Generic.List[LabAccount]]::new()
    [System.Collections.Generic.List[LabAccount]] $Computers = [System.Collections.Generic.List[LabAccount]]::new()
    [System.Collections.Generic.List[LabGroup]] $Groups = [System.Collections.Generic.List[LabGroup]]::new()
    [System.Collections.Specialized.OrderedDictionary] $Summary = [System.Collections.Specialized.OrderedDictionary]::new()
    [hashtable] $CountryByCode = @{}
    [hashtable] $CompanyByCode = @{}
    [hashtable] $Layout
    [hashtable] $UnitDescriptions = @{}

    hidden [System.Random] $Random
    hidden [System.Collections.Generic.Dictionary[string, string]] $UnitByKey = [System.Collections.Generic.Dictionary[string, string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    hidden [System.Collections.Generic.HashSet[string]] $TakenSams = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    hidden [System.Collections.Generic.Dictionary[string, int]] $NextSuffix = [System.Collections.Generic.Dictionary[string, int]]::new([System.StringComparer]::OrdinalIgnoreCase)
    hidden [System.Collections.Generic.HashSet[string]] $TakenNames = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    hidden [System.Collections.Generic.Dictionary[string, string]] $Tokens = [System.Collections.Generic.Dictionary[string, string]]::new()
    hidden [datetime] $Today = [datetime]::UtcNow.Date
    hidden [int] $EmployeeNumber = 1000000
    hidden [int] $ExternalNumber = 500000
    hidden [System.Collections.Generic.List[object]] $MainPeople = [System.Collections.Generic.List[object]]::new()
    [System.Collections.Generic.List[object]] $Adversaries = [System.Collections.Generic.List[object]]::new()

    static [regex] $RdnSpecial = [regex]::new('[,+"\\<>;=]')
    static [regex] $Marks = [regex]::new('\p{Mn}')
    static [regex] $NotTokenCharacter = [regex]::new('[^a-z0-9]')
    static [regex] $NotAlphanumeric = [regex]::new('[^A-Za-z0-9]')
    static [regex] $FeminineEnding = [regex]::new('(?<=sk|ck|dzk)i(?=-|$)')

    LabPlanner([hashtable] $options, [hashtable] $catalog) {
        $this.Options = $options
        $this.Catalog = $catalog
        $this.Random = [System.Random]::new($options.Seed)
        $this.Layout = @{}
        foreach ($key in $catalog.Layout.Keys) {
            $value = $catalog.Layout[$key]
            if ($key -eq 'Tiers') {
                $this.Layout[$key] = [string[]] @(foreach ($tier in $value) { $tier.Name })
                foreach ($tier in $value) { $this.UnitDescriptions[$tier.Name] = $tier.Description }
            }
            else {
                $this.Layout[$key] = $value.Name
                $this.UnitDescriptions[$value.Name] = $value.Description
            }
        }
        foreach ($country in $catalog.Countries) {
            $country.SiteWeights = [double[]] @(foreach ($site in $country.Sites) { $site.Weight })
            $this.CountryByCode[$country.Code] = $country
        }
        foreach ($company in $catalog.Companies) {
            if ($company.Tag -notmatch '^[A-Za-z]{2}$') { throw "The tag of company '$($company.Code)' must be two letters." }
            foreach ($code in $company.Countries) { if (-not $this.CountryByCode.ContainsKey($code)) { throw "Company '$($company.Code)' names the country '$code', which `$Catalog.Countries does not hold." } }
            $this.CompanyByCode[$company.Code] = $company
        }
    }

    static [string] EscapeRdn([string] $value) {
        $escaped = [LabPlanner]::RdnSpecial.Replace($value, '\$0')
        if ($escaped.StartsWith(' ') -or $escaped.StartsWith('#')) { $escaped = '\' + $escaped }
        if ($escaped.Length -gt 1 -and $escaped.EndsWith(' ') -and $escaped[$escaped.Length - 2] -ne '\') {
            $escaped = $escaped.Substring(0, $escaped.Length - 1) + '\ '
        }
        return $escaped
    }

    static [int[]] SplitCount([int] $total, [double[]] $weights) {
        $counts = [int[]]::new($weights.Length)
        $sum = 0.0
        foreach ($weight in $weights) { $sum += $weight }
        if ($total -le 0 -or $sum -le 0) { return $counts }

        $remainders = [double[]]::new($weights.Length)
        $assigned = 0
        for ($index = 0; $index -lt $weights.Length; $index++) {
            $exact = $total * $weights[$index] / $sum
            $counts[$index] = [int] [Math]::Floor($exact)
            $remainders[$index] = $exact - $counts[$index]
            $assigned += $counts[$index]
        }
        while ($assigned -lt $total) {
            $best = 0
            for ($index = 1; $index -lt $weights.Length; $index++) { if ($remainders[$index] -gt $remainders[$best]) { $best = $index } }
            $counts[$best]++
            $remainders[$best] = -1
            $assigned++
        }
        return $counts
    }

    hidden [bool] Chance([double] $probability) {
        return $this.Random.NextDouble() -lt $probability
    }

    hidden [object] Pick([System.Collections.IList] $items) {
        return $items[$this.Random.Next($items.Count)]
    }

    hidden [System.Collections.Generic.List[object]] Sample([System.Collections.IList] $items, [int] $count) {
        $result = [System.Collections.Generic.List[object]]::new()
        if ($null -eq $items -or $items.Count -eq 0 -or $count -le 0) { return $result }
        if ($count -ge $items.Count) {
            foreach ($item in $items) { $result.Add($item) }
            return $result
        }
        $taken = [System.Collections.Generic.HashSet[int]]::new()
        while ($result.Count -lt $count) {
            $index = $this.Random.Next($items.Count)
            if ($taken.Add($index)) { $result.Add($items[$index]) }
        }
        return $result
    }

    hidden [int] WeightedIndex([double[]] $weights) {
        $sum = 0.0
        foreach ($weight in $weights) { $sum += $weight }
        $roll = $this.Random.NextDouble() * $sum
        for ($index = 0; $index -lt $weights.Length; $index++) {
            $roll -= $weights[$index]
            if ($roll -lt 0) { return $index }
        }
        return $weights.Length - 1
    }

    hidden [System.Collections.Generic.List[object]] ListOf([hashtable] $table, [string] $key) {
        $list = $table[$key]
        if ($null -eq $list) {
            $list = [System.Collections.Generic.List[object]]::new()
            $table[$key] = $list
        }
        return $list
    }

    hidden [string] Token([string] $text, [bool] $german) {
        $key = [string] $german + '|' + $text
        $token = $null
        if ($this.Tokens.TryGetValue($key, [ref] $token)) { return $token }

        $folded = $text
        if ($german) { $folded = $folded.Replace('ä', 'ae').Replace('ö', 'oe').Replace('ü', 'ue').Replace('Ä', 'Ae').Replace('Ö', 'Oe').Replace('Ü', 'Ue') }
        $folded = $folded.Replace('ß', 'ss').Replace('ł', 'l').Replace('Ł', 'L').Replace('ø', 'o').Replace('Ø', 'O').Replace('æ', 'ae').Replace('ı', 'i')
        $folded = [LabPlanner]::Marks.Replace($folded.Normalize([System.Text.NormalizationForm]::FormD), '').ToLowerInvariant()
        $token = [LabPlanner]::NotTokenCharacter.Replace($folded, '')
        $this.Tokens[$key] = $token
        return $token
    }

    hidden [string] UniqueSam([string] $name) {
        if ($name.Length -gt 20) { $name = $name.Substring(0, 20) }
        if ($this.TakenSams.Add($name)) { return $name }

        $number = 2
        if ($this.NextSuffix.ContainsKey($name)) { $number = $this.NextSuffix[$name] }
        while ($true) {
            $suffix = [string] $number
            $head = $name
            if ($head.Length + $suffix.Length -gt 20) { $head = $head.Substring(0, 20 - $suffix.Length) }
            $candidate = $head + $suffix
            $number++
            if ($this.TakenSams.Add($candidate)) {
                $this.NextSuffix[$name] = $number
                return $candidate
            }
        }
        return $null
    }

    hidden [string] UniqueCn([string] $name, [string] $unitDn, [string] $sam) {
        if ($name.Length -gt 64) { $name = $name.Substring(0, 64) }
        $key = [LabPlanner]::Marks.Replace($name.Normalize([System.Text.NormalizationForm]::FormD), '').ToUpperInvariant() + '|' + $unitDn
        if ($this.TakenNames.Add($key)) { return $name }

        $suffix = " ($sam)"
        $head = $name
        if ($head.Length + $suffix.Length -gt 64) { $head = $head.Substring(0, 64 - $suffix.Length) }
        $candidate = $head + $suffix
        [void] $this.TakenNames.Add([LabPlanner]::Marks.Replace($candidate.Normalize([System.Text.NormalizationForm]::FormD), '').ToUpperInvariant() + '|' + $unitDn)
        return $candidate
    }

    hidden [string] Unit([string] $top, [string[]] $segments) {
        $key = $top + '|' + ($segments -join '|')
        $found = $null
        if ($this.UnitByKey.TryGetValue($key, [ref] $found)) { return $found }

        $dn = $top
        $partialKey = $top
        for ($index = 0; $index -lt $segments.Length; $index++) {
            $partialKey = $partialKey + '|' + $segments[$index]
            $dn = 'OU=' + [LabPlanner]::EscapeRdn($segments[$index]) + ',' + $dn
            if (-not $this.UnitByKey.ContainsKey($partialKey)) {
                $this.UnitByKey[$partialKey] = $dn
                $unit = [LabUnit]::new()
                $unit.Dn = $dn
                $unit.Name = $segments[$index]
                $unit.Depth = $index + 1
                $unit.Description = $this.UnitDescription($segments, $index)
                $this.Units.Add($unit)
            }
        }
        return $dn
    }

    hidden [string] UnitDescription([string[]] $segments, [int] $index) {
        $segment = $segments[$index]
        if ($index -eq 0 -and $this.CompanyByCode.ContainsKey($segment)) { return $this.CompanyByCode[$segment].Name }
        if ($index -le 2 -and $this.CountryByCode.ContainsKey($segment)) { return "$($this.CompanyByCode[$segments[0]].Name) in $($this.CountryByCode[$segment].Name)." }
        if ($this.UnitDescriptions.ContainsKey($segment)) { return $this.UnitDescriptions[$segment] }
        if ($index -ge 1 -and $segments[$index - 1] -eq $this.Layout.Divisions) { return "Division $segment." }
        if ($index -ge 2 -and $segments[$index - 2] -eq $this.Layout.Divisions) { return "Team $segment of $($segments[$index - 1])." }
        return $segment
    }

    hidden [string] StaffTitle([string] $team) {
        if ($this.Catalog.TeamTitles.ContainsKey($team)) { return $this.Pick($this.Catalog.TeamTitles[$team]) }
        return $this.Pick(@("$team Specialist", "Senior $team Specialist", "$team Analyst"))
    }

    hidden [string] LegalEntity([hashtable] $company, [hashtable] $country) {
        if ($company.ContainsKey('LegalEntity') -and $company.LegalEntity) { return $company.LegalEntity }
        return $country.Company
    }

    hidden [LabAccount] NewPerson([string] $companyCode, [hashtable] $country, [hashtable] $division, [string] $team, [string] $role, [string] $kind, [string] $unitDn, [string] $title, [string] $employer) {
        $rng = $this.Random
        $female = $rng.NextDouble() -lt 0.5
        if ($female) { $names = $country.Female } else { $names = $country.Male }
        $given = $names[$rng.Next($names.Count)]
        $surnames = $country.Surnames
        $surname = $surnames[$rng.Next($surnames.Count)]
        if ($rng.NextDouble() -lt 0.05 -and $country.Code -ne 'SG' -and $country.Code -ne 'IN') { $surname = $surname + '-' + $surnames[$rng.Next($surnames.Count)] }
        if ($female -and $country.FeminineSurnames) { $surname = [LabPlanner]::FeminineEnding.Replace($surname, 'a') }

        $site = $country.Sites[$this.WeightedIndex($country.SiteWeights)]
        $givenToken = $this.Token($given, $country.GermanFold)
        $surnameToken = $this.Token($surname, $country.GermanFold)
        $sam = "$givenToken.$surnameToken"
        if ($sam.Length -gt 20) { $sam = $givenToken.Substring(0, 1) + '.' + $surnameToken }
        $sam = $this.UniqueSam($sam)

        $name = switch ($country.NameStyle) {
            'SurnameComma' { "$surname, $given" }
            'SurnameFirst' { "$surname $given" }
            default { "$given $surname" }
        }
        $display = $name
        if ($kind -eq 'External') {
            $display = "$given $surname (External - $employer)"
        }
        elseif ($kind -eq 'Employee') {
            $roll = $rng.NextDouble()
            if ($roll -lt 0.08) { $display = "$name ($($country.Code)-$($division.Code))" }
            elseif ($roll -lt 0.12) { $display = "$name - $($division.Name)" }
        }
        if (-not $title) { $title = $this.StaffTitle($team) }

        $account = [LabAccount]::new()
        $account.Kind = $kind
        $account.Role = $role
        $account.CompanyCode = $companyCode
        $account.Sam = $sam
        $account.Dn = 'CN=' + [LabPlanner]::EscapeRdn($this.UniqueCn($name, $unitDn, $sam)) + ',' + $unitDn
        $account.DisplayName = $display
        $account.GivenName = $given
        $account.Surname = $surname
        $account.Title = $title
        $account.Department = $division.Name
        $account.Company = $employer
        $account.Country = $country.Code
        $account.City = $site.City
        $account.SiteCode = $site.Code
        $account.DivisionCode = $division.Code
        $account.Team = $team
        $account.Description = "$title, $($division.Name), $($site.City)."

        if ($kind -eq 'External') {
            $this.ExternalNumber++
            $account.EmployeeId = 'X' + $this.ExternalNumber
            $account.EmployeeType = 'Contractor'
            $account.AccountExpires = $this.Today.AddDays($rng.Next(-60, 366)).ToFileTimeUtc()
        }
        else {
            $this.EmployeeNumber++
            $account.EmployeeId = [string] $this.EmployeeNumber
            $account.EmployeeType = 'Employee'
            $account.Enabled = $rng.NextDouble() -ge 0.01
        }

        $this.Accounts.Add($account)
        return $account
    }

    hidden [LabAccount] NewAccount([string] $companyCode, [string] $kind, [string] $sam, [string] $name, [string] $displayName, [string] $unitDn, [string] $description,
        [string] $title, [string] $department, [string] $countryCode, [string] $employer, [bool] $enabled, [bool] $passwordNeverExpires, [string] $managerDn) {
        $account = [LabAccount]::new()
        $account.Kind = $kind
        $account.CompanyCode = $companyCode
        $account.Sam = $sam
        $account.Dn = 'CN=' + [LabPlanner]::EscapeRdn($this.UniqueCn($name, $unitDn, $sam)) + ',' + $unitDn
        $account.DisplayName = $displayName
        $account.Description = $description
        $account.Title = $title
        $account.Department = $department
        $account.Company = $employer
        $account.Country = $countryCode
        $account.Enabled = $enabled
        $account.PasswordNeverExpires = $passwordNeverExpires
        $account.ManagerDn = $managerDn
        $account.EmployeeType = $kind
        $this.Accounts.Add($account)
        return $account
    }

    hidden [LabAccount] NewAdminAccount([LabAccount] $owner, [int] $tierNumber) {
        $tier = $this.Layout.Tiers[$tierNumber]
        $label = $this.Options.PrivilegedTag + '_T' + $tierNumber
        $sam = $this.UniqueSam($this.Options.PrivilegedTag + '_' + $owner.Sam)
        $unitDn = $this.Unit($this.Options.UserTop, @($owner.CompanyCode, $owner.Country, $this.Layout.Privileged, $tier))
        $fullName = "$label $($owner.GivenName) $($owner.Surname)"
        $admin = $this.NewAccount($owner.CompanyCode, 'Admin', $sam, $fullName, $fullName, $unitDn, "$tier administration account of $($owner.Sam).", "$tier Administrator",
            $owner.Department, $owner.Country, $owner.Company, $true, $false, $owner.Dn)
        $admin.GivenName = $owner.GivenName
        $admin.Surname = $owner.Surname
        $admin.EmployeeId = $owner.EmployeeId
        $admin.City = $owner.City
        $admin.AdminTier = $tier
        return $admin
    }

    hidden [LabAccount] NewComputer([string] $kind, [string] $name, [string] $unitDn, [string] $description, [string] $operatingSystem, [string] $version, [string] $managedByDn, [string] $countryCode) {
        if ($name.Length -gt 15 -or -not $this.TakenSams.Add($name + '$')) { throw "The computer name '$name' is too long or planned twice." }

        $computer = [LabAccount]::new()
        $computer.Kind = $kind
        $computer.IsComputer = $true
        $computer.Sam = $name + '$'
        $computer.Dn = 'CN=' + $name + ',' + $unitDn
        $computer.Description = $description
        $computer.OperatingSystem = $operatingSystem
        $computer.OperatingSystemVersion = $version
        $computer.ManagedByDn = $managedByDn
        $computer.Country = $countryCode
        $this.Computers.Add($computer)
        return $computer
    }

    hidden [LabGroup] NewGroup([string] $kind, [string] $name, [string] $unitDn, [string] $displayName, [string] $description, [string] $scope, [string] $managedByDn) {
        $sam = $this.Options.GroupPrefix + $name
        if ($sam.Length -gt 64 -or -not $this.TakenSams.Add($sam)) { throw "The group name '$sam' is too long or planned twice." }

        $group = [LabGroup]::new()
        $group.Kind = $kind
        $group.Sam = $sam
        $group.Dn = 'CN=' + [LabPlanner]::EscapeRdn($sam) + ',' + $unitDn
        $group.DisplayName = $displayName
        $group.Description = $description
        $group.Scope = $scope
        $group.ManagedByDn = $managedByDn
        $this.Groups.Add($group)
        return $group
    }

    hidden [LabGroup] NewList([string] $name, [string] $unitDn, [string] $displayName, [string] $description, [string] $managedByDn, [string] $mailbox) {
        $group = $this.NewGroup('Distribution', $name, $unitDn, $displayName, $description, 'Universal', $managedByDn)
        $group.Category = 'Distribution'
        $group.Mail = $mailbox + '@' + $this.Options.Domain
        return $group
    }

    [void] Build() {
        $companies = $this.Catalog.Companies
        $totals = [LabPlanner]::SplitCount($this.Options.EmployeeCount, [double[]] @(foreach ($company in $companies) { $company.Weight }))
        for ($index = 0; $index -lt $companies.Count; $index++) { $this.BuildCompany($companies[$index], $totals[$index], $index -eq 0) }

        $globalUnit = $this.Unit($this.Options.GroupTop, @($companies[0].Code, $this.Layout.Global))
        $previous = $null
        for ($level = 1; $level -le 6; $level++) {
            $group = $this.NewGroup('Test', "Nested-Level$level", $globalUnit, "Nested Level $level of 6",
                "Level $level of a chain of six nested groups. A member of level 1 is a member of all six.", 'Global', $null)
            if ($previous) { $group.AddMember($previous.Dn) } else { $group.AddMembers($this.Sample($this.MainPeople, 10)) }
            $previous = $group
        }
        $circularA = $this.NewGroup('Test', 'Circular-A', $globalUnit, 'Circular A', 'Holds Circular B, which holds this group.', 'Universal', $null)
        $circularB = $this.NewGroup('Test', 'Circular-B', $globalUnit, 'Circular B', 'Holds Circular A, which holds this group.', 'Universal', $null)
        $circularA.AddMembers($this.Sample($this.MainPeople, 3))
        $circularA.AddMember($circularB.Dn)
        $circularB.AddMember($circularA.Dn)
        [void] $this.NewGroup('Test', 'Empty-Placeholder', $globalUnit, 'Empty Placeholder', 'A group without members.', 'Global', $null)

        $this.Summarize()
    }

    hidden [void] BuildCompany([hashtable] $company, [int] $total, [bool] $main) {
        $userTop = $this.Options.UserTop
        $groupTop = $this.Options.GroupTop
        $computerTop = $this.Options.ComputerTop
        $L = $this.Layout
        $priv = $this.Options.PrivilegedTag
        $co = $company.Code
        $tag = $company.Tag.ToLowerInvariant()
        $hostTag = $company.Tag.ToUpperInvariant()
        $computerBase = @($co)
        $withComputers = [bool] $computerTop

        $countries = @(foreach ($code in $company.Countries) { $this.CountryByCode[$code] })
        $headquarters = $countries[0]
        $hq = $headquarters.Code
        $executiveDivision = $this.Catalog.Divisions[0]
        $businessDivisions = @(foreach ($division in $this.Catalog.Divisions) { if ($company.Divisions -contains $division.Code) { $division } })
        $businessWeights = [double[]] @(foreach ($division in $businessDivisions) { $division.Weight })
        $allRoles = @($this.Catalog.ServerRoles) + @($this.Catalog.TierZeroServers)
        $regulatedCompany = $main

        $employeesByCountry = @{}
        $employeesByDivision = @{}
        $teamMembers = @{}
        $externalsByCountry = @{}
        $peopleBySite = @{}
        $regulated = @{}
        $leaversByTeam = @{}
        $adminsByGroup = @{}
        $heads = @{}
        $leads = [ordered] @{}
        $executiveByCode = [ordered] @{}

        foreach ($country in $countries) {
            $cc = $country.Code
            foreach ($division in @($executiveDivision) + $businessDivisions) {
                if ($division.Code -eq 'EXE' -and $cc -ne $hq) { continue }
                foreach ($team in $division.Teams) { [void] $this.Unit($userTop, @($co, $cc, $L.Divisions, $division.Name, $team)) }
                [void] $this.Unit($groupTop, @($co, $cc, $L.Divisions, $division.Name))
            }
            foreach ($tier in $L.Tiers) {
                [void] $this.Unit($userTop, @($co, $cc, $L.Privileged, $tier))
                [void] $this.Unit($groupTop, @($co, $cc, $L.Privileged, $tier))
            }
            foreach ($segment in @($L.ServiceAccounts, $L.SharedMailboxes, $L.Leavers)) { [void] $this.Unit($userTop, @($co, $cc, $segment)) }
            if ($withComputers) {
                foreach ($role in $allRoles) {
                    [void] $this.Unit($computerTop, $computerBase + @($cc, $L.Servers, $role.Unit))
                    [void] $this.Unit($groupTop, @($co, $cc, $L.Servers, $role.Unit))
                }
                foreach ($type in @($L.Laptops, $L.Desktops, $L.VirtualDesktops)) { [void] $this.Unit($computerTop, $computerBase + @($cc, $L.Workstations, $type)) }
            }
            if ($regulatedCompany -and $country.Regulators.Count -gt 0) { [void] $this.Unit($groupTop, @($co, $cc, $L.Regulators)) }
            if ($main) { [void] $this.Unit($groupTop, @($co, $cc, $L.Applications)) }
            foreach ($segment in @($L.FileShares, $L.DistributionLists, $L.Projects)) { [void] $this.Unit($groupTop, @($co, $cc, $segment)) }
        }
        [void] $this.Unit($groupTop, @($co, $L.Global, $L.Privileged))

        $executiveUnit = $this.Unit($userTop, @($co, $hq, $L.Divisions, $executiveDivision.Name))
        $hqEntity = $this.LegalEntity($company, $headquarters)
        foreach ($executive in $this.Catalog.Executives) {
            $person = $this.NewPerson($co, $headquarters, $executiveDivision, 'Board Office', 'Executive', 'Employee', $executiveUnit, $executive.Title, $hqEntity)
            $person.Enabled = $true
            $person.Description = "$($executive.Title), $hqEntity."
            $executiveByCode[$executive.Code] = $person
        }
        $chiefExecutive = $executiveByCode['CEO']
        foreach ($executive in $executiveByCode.Values) { if ($executive -ne $chiefExecutive) { $executive.ManagerDn = $chiefExecutive.Dn } }
        $boardUnit = $this.Unit($userTop, @($co, $hq, $L.Divisions, $executiveDivision.Name, 'Board Office'))
        $boardStaff = 6
        for ($index = 0; $index -lt $boardStaff; $index++) {
            $person = $this.NewPerson($co, $headquarters, $executiveDivision, 'Board Office', 'Staff', 'Employee', $boardUnit, $null, $hqEntity)
            $person.ManagerDn = $chiefExecutive.Dn
            $this.ListOf($teamMembers, "$hq|EXE|Board Office").Add($person)
            $this.ListOf($employeesByCountry, $hq).Add($person)
        }
        foreach ($executive in $executiveByCode.Values) { $this.ListOf($employeesByCountry, $hq).Add($executive) }

        $countryTotals = [LabPlanner]::SplitCount($total, [double[]] @(foreach ($country in $countries) { $country.Weight }))
        for ($countryIndex = 0; $countryIndex -lt $countries.Count; $countryIndex++) {
            $country = $countries[$countryIndex]
            $cc = $country.Code
            $entity = $this.LegalEntity($company, $country)
            $available = $countryTotals[$countryIndex]
            if ($cc -eq $hq) { $available = [Math]::Max(0, $available - $this.Catalog.Executives.Count - $boardStaff) }

            $weights = [double[]] @(foreach ($division in $businessDivisions) {
                    $focus = 1.0
                    if ($country.Focus.ContainsKey($division.Code)) { $focus = [double] $country.Focus[$division.Code] }
                    $division.Weight * $focus
                })
            $divisionCounts = [LabPlanner]::SplitCount($available, $weights)
            $financialRegulator = $null
            if ($regulatedCompany -and $country.Regulators.Count -gt 0) { $financialRegulator = $country.Regulators[0] }

            for ($divisionIndex = 0; $divisionIndex -lt $businessDivisions.Count; $divisionIndex++) {
                $division = $businessDivisions[$divisionIndex]
                $remaining = $divisionCounts[$divisionIndex]
                if ($remaining -le 0) { continue }

                $headTitle = "Head of $($division.Name) $($country.Name)"
                if ($cc -eq $hq) { $headTitle = "Global Head of $($division.Name)" }
                $head = $this.NewPerson($co, $country, $division, $division.Teams[0], 'Head', 'Employee', $this.Unit($userTop, @($co, $cc, $L.Divisions, $division.Name)), $headTitle, $entity)
                $head.Enabled = $true
                $heads["$cc|$($division.Code)"] = $head
                $this.ListOf($employeesByDivision, "$cc|$($division.Code)").Add($head)
                $this.ListOf($employeesByCountry, $cc).Add($head)
                $remaining--

                $teamCounts = [LabPlanner]::SplitCount($remaining, [double[]] @(foreach ($team in $division.Teams) { 1.0 }))
                $regulatedDivision = $this.Catalog.RegulatedDivisions -contains $division.Code
                for ($teamIndex = 0; $teamIndex -lt $division.Teams.Count; $teamIndex++) {
                    $team = $division.Teams[$teamIndex]
                    $size = $teamCounts[$teamIndex]
                    if ($size -le 0) { continue }

                    $teamUnit = $this.Unit($userTop, @($co, $cc, $L.Divisions, $division.Name, $team))
                    $members = $this.ListOf($teamMembers, "$cc|$($division.Code)|$team")
                    $firstNew = $members.Count

                    $lead = $this.NewPerson($co, $country, $division, $team, 'Lead', 'Employee', $teamUnit, "$team Team Lead", $entity)
                    $lead.Enabled = $true
                    $lead.ManagerDn = $head.Dn
                    $leads["$cc|$($division.Code)|$team"] = $lead
                    $members.Add($lead)

                    for ($index = 1; $index -lt $size; $index++) {
                        $person = $this.NewPerson($co, $country, $division, $team, 'Staff', 'Employee', $teamUnit, $null, $entity)
                        $person.ManagerDn = $lead.Dn
                        if ($financialRegulator -and $regulatedDivision -and $this.Chance(0.2)) {
                            $person.Regulator = $financialRegulator
                            $this.ListOf($regulated, "$cc|$financialRegulator").Add($person)
                        }
                        $members.Add($person)
                    }

                    $byDivision = $this.ListOf($employeesByDivision, "$cc|$($division.Code)")
                    $byCountry = $this.ListOf($employeesByCountry, $cc)
                    for ($index = $firstNew; $index -lt $members.Count; $index++) {
                        $byDivision.Add($members[$index])
                        $byCountry.Add($members[$index])
                    }
                }
            }
        }

        foreach ($head in $heads.Values) {
            if ($head.Country -eq $hq) {
                $executiveCode = 'CEO'
                if ($this.Catalog.DivisionExecutive.ContainsKey($head.DivisionCode)) { $executiveCode = $this.Catalog.DivisionExecutive[$head.DivisionCode] }
                $head.ManagerDn = $executiveByCode[$executiveCode].Dn
            }
            elseif ($heads.ContainsKey("$hq|$($head.DivisionCode)")) { $head.ManagerDn = $heads["$hq|$($head.DivisionCode)"].Dn }
            else { $head.ManagerDn = $chiefExecutive.Dn }
        }

        foreach ($country in $countries) {
            foreach ($person in $this.ListOf($employeesByCountry, $country.Code)) { $this.ListOf($peopleBySite, "$($country.Code)|$($person.SiteCode)").Add($person) }
        }

        for ($countryIndex = 0; $countryIndex -lt $countries.Count; $countryIndex++) {
            $country = $countries[$countryIndex]
            $cc = $country.Code
            $count = [int] [Math]::Round($countryTotals[$countryIndex] * 0.10)
            for ($index = 0; $index -lt $count; $index++) {
                $division = $businessDivisions[$this.WeightedIndex($businessWeights)]
                $team = $this.Pick($division.Teams)
                $vendor = $this.Pick($this.Catalog.Vendors)
                $person = $this.NewPerson($co, $country, $division, $team, 'Staff', 'External', $this.Unit($userTop, @($co, $cc, $L.Divisions, $division.Name, $team)), $null, $vendor)
                $person.Description = "External of $vendor working for $team, $($division.Name)."
                $sponsors = $this.ListOf($employeesByDivision, "$cc|$($division.Code)")
                if ($sponsors.Count -gt 0) { $person.ManagerDn = $this.Pick($sponsors).Dn }
                $this.ListOf($externalsByCountry, $cc).Add($person)
                $this.ListOf($teamMembers, "$cc|$($division.Code)|$team").Add($person)
                $this.ListOf($peopleBySite, "$cc|$($person.SiteCode)").Add($person)
            }
        }

        for ($countryIndex = 0; $countryIndex -lt $countries.Count; $countryIndex++) {
            $country = $countries[$countryIndex]
            $cc = $country.Code
            $entity = $this.LegalEntity($company, $country)
            $unitDn = $this.Unit($userTop, @($co, $cc, $L.Leavers))
            $count = [int] [Math]::Round($countryTotals[$countryIndex] * 0.03)
            for ($index = 0; $index -lt $count; $index++) {
                $division = $businessDivisions[$this.WeightedIndex($businessWeights)]
                $team = $this.Pick($division.Teams)
                $person = $this.NewPerson($co, $country, $division, $team, 'Staff', 'Leaver', $unitDn, $null, $entity)
                $left = $this.Today.AddDays(-$this.Random.Next(1, 400)).ToString('yyyy-MM-dd')
                $person.Enabled = $false
                $person.EmployeeType = 'Employee'
                $person.Description = "Left on $left. Formerly $($person.Title), $($division.Name)."
                if ($this.Chance(0.5)) { $this.ListOf($leaversByTeam, "$cc|$($division.Code)|$team").Add($person) }
            }
        }

        foreach ($country in $countries) {
            $cc = $country.Code
            $entity = $this.LegalEntity($company, $country)
            $itHead = $heads["$cc|IT"]
            $itHeadDn = $null
            if ($itHead) { $itHeadDn = $itHead.Dn }

            $tierZeroOwners = [System.Collections.Generic.List[object]]::new()
            if ($itHead) { $tierZeroOwners.Add($itHead) }
            foreach ($team in @('IT Security', 'Infrastructure')) { if ($leads.Contains("$cc|IT|$team")) { $tierZeroOwners.Add($leads["$cc|IT|$team"]) } }
            foreach ($owner in $tierZeroOwners) {
                $admin = $this.NewAdminAccount($owner, 0)
                foreach ($groupName in $this.Sample(@('T0-DirectoryAdmins', 'T0-ServerAdmins', 'T0-PKIAdmins'), 2)) { $this.ListOf($adminsByGroup, "$cc|$groupName").Add($admin) }
            }

            foreach ($team in @('Service Desk', 'Infrastructure', 'Network', 'Data Platform', 'Application Development', 'IT Security')) {
                foreach ($person in $this.ListOf($teamMembers, "$cc|IT|$team")) {
                    if ($person.Kind -ne 'Employee') { continue }
                    if ($team -eq 'Service Desk') {
                        if (-not $this.Chance(0.4)) { continue }
                        $admin = $this.NewAdminAccount($person, 2)
                        $this.ListOf($adminsByGroup, "$cc|T2-WorkstationAdmins").Add($admin)
                        $this.ListOf($adminsByGroup, "$cc|T2-ServiceDesk").Add($admin)
                        if ($this.Chance(0.3)) { $this.ListOf($adminsByGroup, "$cc|T2-LAPSReaders").Add($admin) }
                    }
                    else {
                        if (-not $this.Chance(0.2)) { continue }
                        $admin = $this.NewAdminAccount($person, 1)
                        $choices = $this.Catalog.TierOneByTeam[$team]
                        foreach ($groupName in $this.Sample($choices, [Math]::Min(2, $choices.Count))) { $this.ListOf($adminsByGroup, "$cc|$groupName").Add($admin) }
                    }
                }
            }

            $tierZeroUnit = $this.Unit($userTop, @($co, $cc, $L.Privileged, $L.Tiers[0]))
            for ($number = 1; $number -le 2; $number++) {
                $label = '{0}_BG Break Glass {1:D2} ({2} {3})' -f $priv, $number, $co, $cc
                $sam = $this.UniqueSam(('{0}_BG_{1}{2}_{3:D2}' -f $priv, $hostTag, $cc, $number))
                $breakGlass = $this.NewAccount($co, 'BreakGlass', $sam, $label, $label, $tierZeroUnit, 'Emergency access. Every sign-in raises an alert.',
                    'Break Glass Account', 'Information Technology', $cc, $entity, $true, $true, $itHeadDn)
                $breakGlass.AdminTier = $L.Tiers[0]
                $this.ListOf($adminsByGroup, "$cc|T0-BreakGlass").Add($breakGlass)
                $this.ListOf($adminsByGroup, "$cc|T0-DirectoryAdmins").Add($breakGlass)
            }
        }

        foreach ($country in @(if ($withComputers) { $countries })) {
            $cc = $country.Code
            $number = 0
            $people = [System.Collections.Generic.List[object]]::new($this.ListOf($employeesByCountry, $cc))
            $people.AddRange($this.ListOf($externalsByCountry, $cc))
            $laptops = $this.Unit($computerTop, $computerBase + @($cc, $L.Workstations, $L.Laptops))
            $desktops = $this.Unit($computerTop, $computerBase + @($cc, $L.Workstations, $L.Desktops))
            $virtual = $this.Unit($computerTop, $computerBase + @($cc, $L.Workstations, $L.VirtualDesktops))
            foreach ($person in $people) {
                $types = if ($person.Kind -eq 'External') {
                    if ($this.Chance(0.8)) { 'V' } else { 'L' }
                }
                else {
                    $roll = $this.Random.NextDouble()
                    if ($roll -lt 0.7) { 'L' } elseif ($roll -lt 0.9) { 'D' } else { 'V' }
                    if ($this.Chance(0.06)) { 'D' }
                }
                foreach ($type in $types) {
                    $number++
                    $os = 'Windows 11 Enterprise'
                    $version = '10.0 (26100)'
                    $unitDn = $laptops
                    $label = 'Laptop'
                    if ($type -eq 'D') { $unitDn = $desktops; $label = 'Desktop' }
                    elseif ($type -eq 'V') { $unitDn = $virtual; $label = 'Virtual desktop'; $os = 'Windows 11 Enterprise multi-session' }
                    if ($type -ne 'V' -and $this.Chance(0.12)) { $os = 'Windows 10 Enterprise'; $version = '10.0 (19045)' }
                    $name = '{0}{1}{2}{3}{4:D6}' -f $hostTag, $cc, $person.SiteCode, $type, $number
                    [void] $this.NewComputer('Workstation', $name, $unitDn, "$label of $($person.DisplayName)", $os, $version, $person.Dn, $cc)
                }
            }
        }

        $serversByRole = @{}
        $serversByCountryApp = @{}
        $roleWeights = [double[]] @(foreach ($role in $this.Catalog.ServerRoles) { $role.Weight })
        $serverOs = @(
            @('Windows Server 2025 Standard', '10.0 (26100)'), @('Windows Server 2022 Standard', '10.0 (20348)'),
            @('Windows Server 2019 Standard', '10.0 (17763)'), @('Windows Server 2016 Standard', '10.0 (14393)')
        )
        $serverOsWeights = [double[]] @(20, 45, 30, 5)
        $environments = @('PROD', 'PROD', 'PROD', 'UAT', 'DEV')

        for ($countryIndex = 0; $withComputers -and $countryIndex -lt $countries.Count; $countryIndex++) {
            $country = $countries[$countryIndex]
            $cc = $country.Code
            $owners = [System.Collections.Generic.List[object]]::new()
            foreach ($team in @('Infrastructure', 'Application Development', 'Data Platform', 'Network')) { if ($leads.Contains("$cc|IT|$team")) { $owners.Add($leads["$cc|IT|$team"]) } }
            if ($owners.Count -eq 0 -and $heads.ContainsKey("$cc|IT")) { $owners.Add($heads["$cc|IT"]) }
            if ($owners.Count -eq 0) { $owners.Add($this.Pick($this.ListOf($employeesByCountry, $cc))) }

            $count = [Math]::Max(12, [int] [Math]::Round($countryTotals[$countryIndex] * 0.03))
            $roles = [System.Collections.Generic.List[object]]::new()
            foreach ($role in $this.Catalog.TierZeroServers) { $roles.Add($role) }
            for ($index = 0; $index -lt $count; $index++) { $roles.Add($this.Catalog.ServerRoles[$this.WeightedIndex($roleWeights)]) }

            $numbers = @{}
            foreach ($role in $roles) {
                $numbers[$role.Code] = 1 + [int] $numbers[$role.Code]
                $site = $country.Sites[0]
                if ($country.Sites.Count -gt 1 -and $this.Chance(0.3)) { $site = $this.Pick($country.Sites) }
                $name = '{0}{1}{2}{3}{4:D4}' -f $hostTag, $cc, $site.Code, $role.Code, $numbers[$role.Code]
                $environment = $this.Pick($environments)
                $os = $serverOs[$this.WeightedIndex($serverOsWeights)]
                $application = $null
                $description = "$($role.Description) ($environment)"
                if ($role.TierZero) { $description = $role.Description }
                elseif ($role.HasApplication) {
                    $application = $this.Pick($this.Catalog.Applications)
                    $description = "$($role.Description) for $($application.Name) ($environment)"
                }

                $server = $this.NewComputer('Server', $name, $this.Unit($computerTop, $computerBase + @($cc, $L.Servers, $role.Unit)), $description, $os[0], $os[1], $this.Pick($owners).Dn, $cc)
                $server.Role = $role.Code
                $server.Team = $role.Unit
                if ($application) {
                    $server.Application = $application.Name
                    $this.ListOf($serversByCountryApp, "$cc|$($application.Name)").Add($server)
                }
                $this.ListOf($serversByRole, "$cc|$($role.Code)").Add($server)
            }
        }

        $serviceAccounts = @{}
        foreach ($country in $countries) {
            $cc = $country.Code
            $entity = $this.LegalEntity($company, $country)
            $unitDn = $this.Unit($userTop, @($co, $cc, $L.ServiceAccounts))
            $ownerDn = $null
            if ($heads.ContainsKey("$cc|IT")) { $ownerDn = $heads["$cc|IT"].Dn }
            foreach ($purpose in @('backup', 'monitor', 'scanner', 'deploy', 'print', 'sync')) {
                $sam = $this.UniqueSam("svc-$tag-$($cc.ToLowerInvariant())-$purpose")
                $account = $this.NewAccount($co, 'Service', $sam, $sam, "Service Account - $purpose ($co $cc)", $unitDn, "Runs the $purpose jobs of $($company.Name) in $($country.Name).",
                    'Service Account', 'Information Technology', $cc, $entity, $true, $true, $ownerDn)
                $this.ListOf($serviceAccounts, "$cc|infrastructure").Add($account)
                if ($purpose -eq 'backup') { $this.ListOf($adminsByGroup, "$cc|T1-BackupOperators").Add($account) }
            }
        }
        $applicationKeys = [System.Collections.Generic.List[string]]::new()
        foreach ($key in $serversByCountryApp.Keys) { $applicationKeys.Add($key) }
        $applicationKeys.Sort([System.StringComparer]::Ordinal)
        foreach ($key in $applicationKeys) {
            $cc, $applicationName = $key -split '\|'
            $servers = $serversByCountryApp[$key]
            $token = $applicationName.ToLowerInvariant()
            if ($token.Length -gt 9) { $token = $token.Substring(0, 9) }
            $sam = $this.UniqueSam("svc-$tag-$($cc.ToLowerInvariant())-$token")
            $account = $this.NewAccount($co, 'Service', $sam, $sam, "Service Account - $applicationName ($co $cc)", $this.Unit($userTop, @($co, $cc, $L.ServiceAccounts)),
                "Runs $applicationName on $($servers.Count) servers of $($company.Name) in $($this.CountryByCode[$cc].Name).", 'Service Account', 'Information Technology', $cc,
                $this.LegalEntity($company, $this.CountryByCode[$cc]), $true, $true, $servers[0].ManagedByDn)
            $this.ListOf($serviceAccounts, $key).Add($account)
        }

        foreach ($country in $countries) {
            $cc = $country.Code
            $entity = $this.LegalEntity($company, $country)
            $unitDn = $this.Unit($userTop, @($co, $cc, $L.SharedMailboxes))
            foreach ($division in $businessDivisions) {
                $sam = $this.UniqueSam("mbx-$tag-$($cc.ToLowerInvariant())-$($division.Code.ToLowerInvariant())")
                $name = "$($division.Name) Team Mailbox ($co $cc)"
                [void] $this.NewAccount($co, 'Shared', $sam, $name, $name, $unitDn, "Shared mailbox of $($division.Name) of $($company.Name) in $($country.Name).", 'Shared Mailbox', $division.Name, $cc, $entity, $false, $false, $null)
            }
            if ($main -and $cc -eq $hq) {
                foreach ($mailbox in $this.Catalog.SpecialMailboxes) {
                    $sam = $this.UniqueSam("mbx-$tag-$($cc.ToLowerInvariant())-$($mailbox.Sam)")
                    [void] $this.NewAccount($co, 'Shared', $sam, $mailbox.Name, $mailbox.Name, $unitDn, 'Shared mailbox.', 'Shared Mailbox', $null, $cc, $entity, $false, $false, $null)
                }
            }
        }

        $divisionGroupByKey = @{}
        $teamGroupsByCode = @{}
        $countryGroups = @{}
        $privilegedByKey = @{}
        $projectGroups = [System.Collections.Generic.List[object]]::new()

        foreach ($country in $countries) {
            $cc = $country.Code
            $countryUnit = $this.Unit($groupTop, @($co, $cc))
            $divisionGroups = [System.Collections.Generic.List[object]]::new()
            $managerGroups = [System.Collections.Generic.List[object]]::new()
            $itHeadDn = $null
            if ($heads.ContainsKey("$cc|IT")) { $itHeadDn = $heads["$cc|IT"].Dn }

            foreach ($division in @($executiveDivision) + $businessDivisions) {
                if ($division.Code -eq 'EXE' -and $cc -ne $hq) { continue }
                $code = $division.Code
                $unitDn = $this.Unit($groupTop, @($co, $cc, $L.Divisions, $division.Name))
                $head = $heads["$cc|$code"]
                if ($code -eq 'EXE') { $head = $chiefExecutive }
                $headDn = $null
                if ($head) { $headDn = $head.Dn }

                $divisionGroup = $this.NewGroup('Division', "$co-$cc-DIV-$code", $unitDn, "$($division.Name) ($co $cc)",
                    "Everybody in $($division.Name) of $($company.Name) in $($country.Name), through the groups of its teams.", 'Global', $headDn)
                $managers = $this.NewGroup('Division', "$co-$cc-DIV-$code-Managers", $unitDn, "$($division.Name) Managers ($co $cc)",
                    "Head and team leads of $($division.Name) of $($company.Name) in $($country.Name).", 'Global', $headDn)
                $divisionGroup.AddMember($headDn)
                $managers.AddMember($headDn)
                if ($code -eq 'EXE') {
                    $divisionGroup.AddMembers($executiveByCode.Values)
                    $managers.AddMembers($executiveByCode.Values)
                }

                $teamGroups = [System.Collections.Generic.List[object]]::new()
                foreach ($team in $division.Teams) {
                    $ownerDn = $headDn
                    if ($leads.Contains("$cc|$code|$team")) {
                        $ownerDn = $leads["$cc|$code|$team"].Dn
                        $managers.AddMember($ownerDn)
                    }
                    $teamGroup = $this.NewGroup('Team', "$co-$cc-TEAM-$code-" + [LabPlanner]::NotAlphanumeric.Replace($team, ''), $unitDn, "$team - $($division.Name) ($co $cc)",
                        "Members of the $team team of $($division.Name) of $($company.Name) in $($country.Name).", 'Global', $ownerDn)
                    $teamGroup.AddMembers($this.ListOf($teamMembers, "$cc|$code|$team"))
                    $teamGroup.AddMembers($this.ListOf($leaversByTeam, "$cc|$code|$team"))
                    $divisionGroup.AddMember($teamGroup.Dn)
                    $teamGroups.Add($teamGroup)
                }
                $divisionGroups.Add($divisionGroup)
                $managerGroups.Add($managers)
                $divisionGroupByKey["$cc|$code"] = $divisionGroup
                $this.ListOf($teamGroupsByCode, $code).AddRange($teamGroups)
                if ($code -eq 'EXE') { continue }

                $shareUnit = $this.Unit($groupTop, @($co, $cc, $L.FileShares))
                $readers = $this.NewGroup('FileShare', "$co-$cc-FS-$code-RO", $shareUnit, "Share $($division.Name) ($co $cc) - Read",
                    "Read access to the $($division.Name) share of $($company.Name) in $($country.Name).", 'DomainLocal', $headDn)
                $writers = $this.NewGroup('FileShare', "$co-$cc-FS-$code-RW", $shareUnit, "Share $($division.Name) ($co $cc) - Change",
                    "Change access to the $($division.Name) share of $($company.Name) in $($country.Name).", 'DomainLocal', $headDn)
                $readers.AddMember($divisionGroup.Dn)
                $writers.AddMember($managers.Dn)
                if ($teamGroups.Count -gt 0) { $writers.AddMember($this.Pick($teamGroups).Dn) }
                foreach ($teamGroup in $teamGroups) {
                    $shareName = $teamGroup.Sam.Substring($this.Options.GroupPrefix.Length).Replace("$co-$cc-TEAM-", "$co-$cc-FS-") + '-RW'
                    $teamShare = $this.NewGroup('FileShare', $shareName, $shareUnit, "Share $($teamGroup.DisplayName) - Change",
                        "Change access to the team folder of $($teamGroup.DisplayName).", 'DomainLocal', $teamGroup.ManagedByDn)
                    $teamShare.AddMember($teamGroup.Dn)
                }

                $list = $this.NewList("$co-$cc-DL-$code", $this.Unit($groupTop, @($co, $cc, $L.DistributionLists)), "$($division.Name) $($company.Name) $($country.Name)",
                    "Mail to everybody in $($division.Name) of $($company.Name) in $($country.Name).", $headDn, "dl-$tag-$($cc.ToLowerInvariant())-$($code.ToLowerInvariant())")
                $list.AddMember($divisionGroup.Dn)
            }

            $allEmployees = $this.NewGroup('Country', "$co-$cc-All-Employees", $countryUnit, "All Employees ($co $cc)", "Every employee of $($company.Name) in $($country.Name), through the groups of the divisions.", 'Global', $null)
            $allEmployees.AddMembers($divisionGroups)
            $allExternals = $this.NewGroup('Country', "$co-$cc-All-Externals", $countryUnit, "All Externals ($co $cc)", "Every external of $($company.Name) in $($country.Name).", 'Global', $null)
            $allExternals.AddMembers($this.ListOf($externalsByCountry, $cc))
            $allManagers = $this.NewGroup('Country', "$co-$cc-All-Managers", $countryUnit, "All Managers ($co $cc)", "Every head and team lead of $($company.Name) in $($country.Name).", 'Global', $null)
            $allManagers.AddMembers($managerGroups)
            $countryGroups[$cc] = @($allEmployees, $allExternals, $allManagers)

            foreach ($site in $country.Sites) {
                $siteGroup = $this.NewGroup('Site', "$co-$cc-Site-$($site.Code)", $countryUnit, "Site $($site.City) - All Staff ($co)", "Everybody of $($company.Name) whose office is in $($site.City).", 'Global', $null)
                $siteGroup.AddMembers($this.ListOf($peopleBySite, "$cc|$($site.Code)"))
                $siteList = $this.NewList("$co-$cc-DL-Site-$($site.Code)", $this.Unit($groupTop, @($co, $cc, $L.DistributionLists)), "$($company.Name) $($site.City) Office",
                    "Mail to everybody of $($company.Name) in the $($site.City) office.", $null, "dl-$tag-$($cc.ToLowerInvariant())-$($site.Code.ToLowerInvariant())")
                $siteList.AddMember($siteGroup.Dn)
            }

            if ($regulatedCompany -and $country.Regulators.Count -gt 0) {
                $unitDn = $this.Unit($groupTop, @($co, $cc, $L.Regulators))
                $complianceDn = $null
                if ($heads.ContainsKey("$cc|CMP")) { $complianceDn = $heads["$cc|CMP"].Dn }
                foreach ($regulator in $country.Regulators) {
                    $staff = $this.ListOf($regulated, "$cc|$regulator")
                    $staffGroup = $this.NewGroup('Regulated', "$co-$cc-$regulator-Staff", $unitDn, "$regulator Staff ($co $cc)", $this.Catalog.Regulators[$regulator], 'Global', $complianceDn)
                    $staffGroup.AddMembers($staff)
                    $holders = $this.NewGroup('Regulated', "$co-$cc-$regulator-KeyFunctionHolders", $unitDn, "$regulator Key Function Holders ($co $cc)",
                        "Holders of key functions the $regulator register lists for $($company.Name) in $($country.Name).", 'Global', $complianceDn)
                    foreach ($code in $this.Catalog.RegulatedDivisions) { if ($heads.ContainsKey("$cc|$code")) { $holders.AddMember($heads["$cc|$code"].Dn) } }
                    $holders.AddMembers($this.Sample($staff, 3))
                    $auditors = $this.NewGroup('Regulated', "$co-$cc-$regulator-Auditors", $unitDn, "$regulator Auditors ($co $cc)",
                        "External auditors of the $regulator-supervised business of $($company.Name) in $($country.Name).", 'Global', $complianceDn)
                    $auditors.AddMembers($this.Sample($this.ListOf($externalsByCountry, $cc), $this.Random.Next(2, 6)))
                    $dataRead = $this.NewGroup('Regulated', "$co-$cc-$regulator-Data-RO", $unitDn, "$regulator Data ($co $cc) - Read",
                        "Read access to the records kept for $regulator in $($country.Name).", 'DomainLocal', $complianceDn)
                    $dataRead.AddMember($staffGroup.Dn)
                    $dataRead.AddMember($auditors.Dn)
                    if ($divisionGroupByKey.ContainsKey("$cc|CMP")) { $dataRead.AddMember($divisionGroupByKey["$cc|CMP"].Dn) }
                    $dataWrite = $this.NewGroup('Regulated', "$co-$cc-$regulator-Data-RW", $unitDn, "$regulator Data ($co $cc) - Change",
                        "Change access to the records kept for $regulator in $($country.Name).", 'DomainLocal', $complianceDn)
                    $dataWrite.AddMember($holders.Dn)
                    $dataWrite.AddMembers($this.Sample($staff, 3))
                }
            }

            foreach ($definition in $this.Catalog.PrivilegedGroups) {
                $group = $this.NewGroup('Privileged', "$priv-$co-$cc-$($definition.Name)", $this.Unit($groupTop, @($co, $cc, $L.Privileged, $L.Tiers[$definition.Tier])),
                    "Privileged: $($definition.Display) ($co $cc)", $definition.Description, 'Global', $itHeadDn)
                $group.AddMembers($this.ListOf($adminsByGroup, "$cc|$($definition.Name)"))
                $privilegedByKey["$cc|$($definition.Name)"] = $group
            }

            foreach ($role in @(if ($withComputers) { $allRoles })) {
                $roleGroup = $privilegedByKey["$cc|$($role.AdminGroup)"]
                $unitDn = $this.Unit($groupTop, @($co, $cc, $L.Servers, $role.Unit))
                foreach ($server in $this.ListOf($serversByRole, "$cc|$($role.Code)")) {
                    $name = $server.Sam.TrimEnd('$')
                    $admins = $this.NewGroup('Server', "$co-$cc-SRV-$name-Admins", $unitDn, "$name - Administrators", "Local administrators of $name.", 'DomainLocal', $server.ManagedByDn)
                    $remote = $this.NewGroup('Server', "$co-$cc-SRV-$name-RDP", $unitDn, "$name - Remote Desktop", "May sign in to $name over Remote Desktop.", 'DomainLocal', $server.ManagedByDn)
                    $admins.AddMember($roleGroup.Dn)
                    $admins.AddMembers($this.Sample($roleGroup.Members, $this.Random.Next(0, 3)))
                    if ($server.Application) { $admins.AddMembers($this.ListOf($serviceAccounts, "$cc|$($server.Application)")) }
                    $remote.AddMember($server.ManagedByDn)
                    $remote.AddMember($admins.Dn)
                }
            }

            $people = [System.Collections.Generic.List[object]]::new($this.ListOf($employeesByCountry, $cc))
            $people.AddRange($this.ListOf($externalsByCountry, $cc))
            $projectUnit = $this.Unit($groupTop, @($co, $cc, $L.Projects))
            $projectCount = [Math]::Max(5, [int] [Math]::Round($this.ListOf($employeesByCountry, $cc).Count / 40))
            $projectNames = $this.Catalog.ProjectNames
            for ($index = 0; $index -lt $projectCount; $index++) {
                $project = $projectNames[$index % $projectNames.Count]
                $phase = [int] [Math]::Floor($index / $projectNames.Count) + 1
                $members = $this.Sample($people, $this.Random.Next(5, 61))
                if ($members.Count -eq 0) { continue }
                $group = $this.NewGroup('Project', ('{0}-{1}-PRJ-{2}{3:D2}' -f $co, $cc, $project, $phase), $projectUnit, ('Project {0} {1:D2} ({2} {3})' -f $project, $phase, $co, $cc),
                    ('Members of project {0}, phase {1}, run by {2} from {3}.' -f $project, $phase, $company.Name, $country.Name), 'Global', $members[0].Dn)
                $group.AddMembers($members)
                $projectGroups.Add($group)
            }
        }

        $everybody = [System.Collections.Generic.List[object]]::new()
        foreach ($country in $countries) { $everybody.AddRange($this.ListOf($employeesByCountry, $country.Code)) }
        if ($main) { $this.MainPeople = $everybody }
        foreach ($group in $projectGroups) {
            if ($this.Chance(0.15)) { $group.AddMembers($this.Sample($everybody, $this.Random.Next(1, 6))) }
        }

        if ($main) {
            foreach ($application in $this.Catalog.Applications) {
                $homeCountry = $application.Home
                if ($company.Countries -notcontains $homeCountry) { $homeCountry = $hq }
                $code = $application.Division
                $unitDn = $this.Unit($groupTop, @($co, $homeCountry, $L.Applications))
                $owners = [System.Collections.Generic.List[object]]::new()
                if ($heads.ContainsKey("$homeCountry|$code")) { $owners.Add($heads["$homeCountry|$code"]) }
                foreach ($lead in $leads.Values) { if ($owners.Count -lt 2 -and $lead.Country -eq $homeCountry -and $lead.DivisionCode -eq $code) { $owners.Add($lead) } }
                if ($owners.Count -eq 0) { $owners.Add($this.Pick($this.ListOf($employeesByCountry, $homeCountry))) }
                $ownerDn = $owners[0].Dn
                $name = $application.Name

                $ownerGroup = $this.NewGroup('Application', "$co-APP-$name-Owners", $unitDn, "$name - Owners", "Owners of $name. They approve access to it.", 'Global', $ownerDn)
                $ownerGroup.AddMembers($owners)
                $users = $this.NewGroup('Application', "$co-APP-$name-Users", $unitDn, "$name - Users", "May use $name.", 'DomainLocal', $ownerDn)
                $powerUsers = $this.NewGroup('Application', "$co-APP-$name-PowerUsers", $unitDn, "$name - Power Users", "May change the reference data of $name.", 'DomainLocal', $ownerDn)
                $appAdmins = $this.NewGroup('Application', "$co-APP-$name-Admins", $unitDn, "$name - Administrators", "Administers $name.", 'DomainLocal', $ownerDn)

                $teamGroups = $this.ListOf($teamGroupsByCode, $code)
                $users.AddMembers($this.Sample($teamGroups, $this.Random.Next(2, 6)))
                $users.AddMembers($this.Sample($everybody, $this.Random.Next(5, 31)))
                $powerUsers.AddMembers($this.Sample($teamGroups, 1))
                $powerUsers.AddMembers($this.Sample($everybody, $this.Random.Next(3, 11)))
                $appAdmins.AddMember($ownerGroup.Dn)
                $appAdmins.AddMembers($this.Sample($privilegedByKey["$homeCountry|T1-ApplicationServerAdmins"].Members, $this.Random.Next(1, 4)))
                foreach ($country in $countries) { $appAdmins.AddMembers($this.ListOf($serviceAccounts, "$($country.Code)|$name")) }
            }
        }

        $planted = 0
        foreach ($plant in $this.Catalog.Adversaries) {
            $planted++
            $division = $this.Pick($businessDivisions)
            $team = $this.Pick($division.Teams)
            $surname = $this.Pick($headquarters.Surnames)
            $given = 'Eve'
            $personName = switch ($headquarters.NameStyle) {
                'SurnameComma' { "$surname, $given" }
                'SurnameFirst' { "$surname $given" }
                default { "$given $surname" }
            }
            $sam = $this.UniqueSam("eve.$($this.Token($surname, $headquarters.GermanFold))")
            $title = $this.StaffTitle($team)
            $unitDn = $this.Unit($userTop, @($co, $hq, $L.Divisions, $division.Name, $team))
            $description = "$title, $($division.Name), $($headquarters.Sites[0].City)."
            $neverExpires = $false
            if ($plant.Placement -eq 'Leavers') {
                $unitDn = $this.Unit($userTop, @($co, $hq, $L.Leavers))
                $description = "Left on $($this.Today.AddDays(-$this.Random.Next(30, 400)).ToString('yyyy-MM-dd')). Formerly $title, $($division.Name)."
            }
            elseif ($plant.Placement -eq 'ServiceAccounts') {
                $sam = $this.UniqueSam("svc-$tag-$($hq.ToLowerInvariant())-update")
                $personName = $sam
                $unitDn = $this.Unit($userTop, @($co, $hq, $L.ServiceAccounts))
                $description = "Runs the update jobs of $($company.Name) in $($headquarters.Name)."
                $title = 'Service Account'
                $neverExpires = $true
            }
            $display = $personName
            if ($plant.Placement -eq 'ServiceAccounts') { $display = "Service Account - update ($co $hq)" }
            $eveAccount = $this.NewAccount($co, 'Adversary', $sam, $personName, $display, $unitDn, $description, $title, $division.Name, $hq, $hqEntity, $true, $neverExpires, $null)
            if ($plant.Placement -ne 'ServiceAccounts') {
                $eveAccount.GivenName = $given
                $eveAccount.Surname = $surname
                $eveAccount.City = $headquarters.Sites[0].City
                $eveAccount.EmployeeType = 'Employee'
                $this.EmployeeNumber++
                $eveAccount.EmployeeId = [string] $this.EmployeeNumber
                if ($heads.ContainsKey("$hq|$($division.Code)")) { $eveAccount.ManagerDn = $heads["$hq|$($division.Code)"].Dn }
            }

            $target = $privilegedByKey["$hq|$($plant.Group)"]
            $path = 'direct member'
            if ($plant.Via -eq 'Project') {
                $hqProjects = @(foreach ($group in $projectGroups) { if ($group.Sam -like "*$co-$hq-PRJ-*") { $group } })
                $carrier = $this.Pick($hqProjects)
                $carrier.AddMember($eveAccount.Dn)
                $target.AddMember($carrier.Dn)
                $path = "member of $($carrier.Sam), which is a member"
            }
            else {
                $target.AddMember($eveAccount.Dn)
            }
            $this.Adversaries.Add([pscustomobject] @{ Company = $co; Sam = $eveAccount.Sam; Placement = $plant.Placement; Group = $target.Sam; Path = $path; Dn = $eveAccount.Dn })
        }

        $globalUnit = $this.Unit($groupTop, @($co, $L.Global))
        $globalPrivilegedUnit = $this.Unit($groupTop, @($co, $L.Global, $L.Privileged))
        $everyone = @(
            @('All-Employees', 'All Employees', 'Every employee of the company, through the groups of its countries.'),
            @('All-Externals', 'All Externals', 'Every external of the company, through the groups of its countries.'),
            @('All-Managers', 'All Managers', 'Every head and team lead of the company, through the groups of its countries.')
        )
        for ($index = 0; $index -lt $everyone.Count; $index++) {
            $group = $this.NewGroup('Global', "$co-$($everyone[$index][0])", $globalUnit, "$($everyone[$index][1]) ($co)", $everyone[$index][2], 'Universal', $executiveByCode['CHRO'].Dn)
            foreach ($country in $countries) { $group.AddMember($countryGroups[$country.Code][$index].Dn) }
        }

        $securityOwner = $executiveByCode['CIO'].Dn
        $tierGroups = [System.Collections.Generic.List[object]]::new()
        foreach ($tierName in @('T0', 'T1', 'T2')) {
            $number = $tierName.Substring(1)
            $group = $this.NewGroup('Privileged', "$priv-$co-$tierName-All", $globalPrivilegedUnit, "Privileged: Tier $number ($co, all countries)", "Every Tier $number group of $($company.Name) in every country.", 'Universal', $securityOwner)
            foreach ($definition in $this.Catalog.PrivilegedGroups) {
                if ($definition.Name.StartsWith("$tierName-")) {
                    foreach ($country in $countries) { $group.AddMember($privilegedByKey["$($country.Code)|$($definition.Name)"].Dn) }
                }
            }
            $tierGroups.Add($group)
        }
        $allTiers = $this.NewGroup('Privileged', "$priv-$co-All-Tiers", $globalPrivilegedUnit, "Privileged: All Tiers ($co)",
            "Everybody with administrative access anywhere in $($company.Name), through three levels of nesting.", 'Universal', $securityOwner)
        $allTiers.AddMembers($tierGroups)
    }

    hidden [void] Summarize() {
        $memberships = 0
        $owners = 0
        $managers = 0
        foreach ($group in $this.Groups) {
            $memberships += $group.Members.Count
            if ($group.ManagedByDn) { $owners++ }
        }
        foreach ($computer in $this.Computers) { if ($computer.ManagedByDn) { $owners++ } }
        foreach ($account in $this.Accounts) { if ($account.ManagerDn) { $managers++ } }

        $this.Summary['Companies'] = $this.Catalog.Companies.Count
        $this.Summary['Countries'] = $this.Catalog.Countries.Count
        $this.Summary['OrganizationalUnits'] = $this.Units.Count
        $this.Summary['Accounts'] = $this.Accounts.Count
        $this.Summary['Computers'] = $this.Computers.Count
        $this.Summary['Groups'] = $this.Groups.Count
        $this.Summary['Objects'] = $this.Units.Count + $this.Accounts.Count + $this.Computers.Count + $this.Groups.Count
        $this.Summary['Memberships'] = $memberships
        $this.Summary['Managers'] = $managers
        $this.Summary['Owners'] = $owners
        $this.Summary['Relationships'] = $memberships + $managers + $owners

        $kinds = [System.Collections.Generic.SortedDictionary[string, int]]::new([System.StringComparer]::Ordinal)
        foreach ($account in $this.Accounts) { $kinds['Accounts.' + $account.Kind] = 1 + $(if ($kinds.ContainsKey('Accounts.' + $account.Kind)) { $kinds['Accounts.' + $account.Kind] } else { 0 }) }
        foreach ($computer in $this.Computers) { $kinds['Computers.' + $computer.Kind] = 1 + $(if ($kinds.ContainsKey('Computers.' + $computer.Kind)) { $kinds['Computers.' + $computer.Kind] } else { 0 }) }
        foreach ($group in $this.Groups) { $kinds['Groups.' + $group.Kind] = 1 + $(if ($kinds.ContainsKey('Groups.' + $group.Kind)) { $kinds['Groups.' + $group.Kind] } else { 0 }) }
        foreach ($pair in $kinds.GetEnumerator()) { $this.Summary[$pair.Key] = $pair.Value }
    }
}
#endregion

#region Directory

Add-Type -AssemblyName System.DirectoryServices, System.DirectoryServices.Protocols

$Marker = 'SyntraLabDirectory'

function Connect-LabDirectory {
    <#
    .SYNOPSIS
        Binds to a domain controller with the session's credentials, signing and sealing every
        message, which is what lets a password be set.
    #>
    param([string] $ServerName)

    if (-not $ServerName) { $ServerName = [System.DirectoryServices.ActiveDirectory.Domain]::GetCurrentDomain().FindDomainController().Name }
    $connection = [System.DirectoryServices.Protocols.LdapConnection]::new($ServerName)
    $connection.AuthType = [System.DirectoryServices.Protocols.AuthType]::Negotiate
    $connection.SessionOptions.ProtocolVersion = 3
    $connection.SessionOptions.ReferralChasing = [System.DirectoryServices.Protocols.ReferralChasingOptions]::None
    $connection.SessionOptions.Signing = $true
    $connection.SessionOptions.Sealing = $true
    $connection.Timeout = [TimeSpan]::FromMinutes(5)
    $connection.Bind()

    $request = [System.DirectoryServices.Protocols.SearchRequest]::new('', '(objectClass=*)', [System.DirectoryServices.Protocols.SearchScope]::Base, [string[]] @('defaultNamingContext', 'dnsHostName'))
    $root = $connection.SendRequest($request).Entries[0]
    $domainDn = [string] $root.Attributes['defaultNamingContext'][0]
    [pscustomobject] @{
        Connection = $connection
        Server = [string] $root.Attributes['dnsHostName'][0]
        DomainDn = $domainDn
        DomainDns = (($domainDn -split ',' | ForEach-Object { $_.Trim().Substring(3) }) -join '.').ToLowerInvariant()
    }
}

function Get-LabException {
    <#
    .SYNOPSIS
        Returns the exception a .NET method threw, without the wrapper PowerShell adds.
    #>
    param([Exception] $Exception)

    while ($Exception -is [System.Management.Automation.MethodInvocationException] -and $null -ne $Exception.InnerException) { $Exception = $Exception.InnerException }
    return $Exception
}

function Test-LabEntry {
    <#
    .SYNOPSIS
        Tells whether an entry exists.
    #>
    param($Connection, [string] $Dn)

    try {
        [void] $Connection.SendRequest([System.DirectoryServices.Protocols.SearchRequest]::new($Dn, '(objectClass=*)', [System.DirectoryServices.Protocols.SearchScope]::Base, [string[]] @('objectClass')))
        return $true
    }
    catch {
        $failure = Get-LabException $_.Exception
        if ($failure -is [System.DirectoryServices.Protocols.DirectoryOperationException] -and $failure.Response.ResultCode -eq 'NoSuchObject') { return $false }
        throw
    }
}

function Find-LabEntry {
    <#
    .SYNOPSIS
        Searches a subtree page by page and returns the distinguished name and most specific
        object class of every entry found.
    #>
    param($Connection, [string] $SearchBase, [string] $Filter)

    $entries = [System.Collections.Generic.List[string[]]]::new()
    $request = [System.DirectoryServices.Protocols.SearchRequest]::new($SearchBase, $Filter, [System.DirectoryServices.Protocols.SearchScope]::Subtree, [string[]] @('objectClass'))
    $paging = [System.DirectoryServices.Protocols.PageResultRequestControl]::new(1000)
    [void] $request.Controls.Add($paging)
    while ($true) {
        $response = $Connection.SendRequest($request)
        foreach ($entry in $response.Entries) {
            $classes = $entry.Attributes['objectClass'].GetValues([string])
            $entries.Add([string[]] @($entry.DistinguishedName, $classes[$classes.Length - 1]))
        }
        $cookie = $null
        foreach ($control in $response.Controls) { if ($control -is [System.DirectoryServices.Protocols.PageResultResponseControl]) { $cookie = $control.Cookie } }
        if ($null -eq $cookie -or $cookie.Length -eq 0) { return , $entries }
        $paging.Cookie = $cookie
    }
}

function New-LabMemberRequest {
    <#
    .SYNOPSIS
        Builds the request that adds members to a group; a member already present is accepted.
    #>
    param([string] $GroupDn, [string[]] $Members)

    $modification = [System.DirectoryServices.Protocols.DirectoryAttributeModification]::new()
    $modification.Name = 'member'
    $modification.Operation = [System.DirectoryServices.Protocols.DirectoryAttributeOperation]::Add
    foreach ($member in $Members) { [void] $modification.Add($member) }
    $request = [System.DirectoryServices.Protocols.ModifyRequest]::new($GroupDn, $modification)
    [void] $request.Controls.Add([System.DirectoryServices.Protocols.PermissiveModifyControl]::new())
    return $request
}

function New-LabAddRequest {
    <#
    .SYNOPSIS
        Builds the request that creates an entry from attribute names and values, leaving out
        empty values, which LDAP does not accept.
    #>
    param([string] $Dn, [System.Collections.IDictionary] $Attributes)

    $request = [System.DirectoryServices.Protocols.AddRequest]::new()
    $request.DistinguishedName = $Dn
    foreach ($pair in $Attributes.GetEnumerator()) {
        if ($null -eq $pair.Value -or '' -eq $pair.Value) { continue }
        if ($pair.Value -is [byte[]]) { [void] $request.Attributes.Add([System.DirectoryServices.Protocols.DirectoryAttribute]::new($pair.Key, [byte[]] $pair.Value)) }
        else { [void] $request.Attributes.Add([System.DirectoryServices.Protocols.DirectoryAttribute]::new($pair.Key, [string] $pair.Value)) }
    }
    return $request
}

function Invoke-LabPhase {
    <#
    .SYNOPSIS
        Sends the requests of a phase with a bounded number in flight and returns what became of
        them. Before a request whose index is in Barriers, every earlier one is answered.
    #>
    param($Connection, [string] $Name, [System.Collections.Generic.List[System.DirectoryServices.Protocols.DirectoryRequest]] $Requests,
        [System.Collections.Generic.HashSet[int]] $Barriers, [int] $ThrottleLimit)

    $isMembers = { param($request) $request -is [System.DirectoryServices.Protocols.ModifyRequest] -and $request.Modifications[0].Name -eq 'member' }
    $planned = 0
    foreach ($request in $Requests) { if (& $isMembers $request) { $planned += $request.Modifications[0].Count } else { $planned++ } }

    $pending = [System.Collections.Generic.Queue[object]]::new()
    $failures = [System.Collections.Generic.SortedDictionary[string, int]]::new()
    $done = 0; $existing = 0; $failed = 0; $warnings = 0; $index = 0
    $clock = [System.Diagnostics.Stopwatch]::StartNew()

    while ($index -lt $Requests.Count -or $pending.Count -gt 0) {
        $mustWait = $pending.Count -gt 0 -and ($pending.Count -ge $ThrottleLimit -or $index -ge $Requests.Count -or ($null -ne $Barriers -and $Barriers.Contains($index)))
        if (-not $mustWait) {
            $request = $Requests[$index]
            $pending.Enqueue([object[]] @($Connection.BeginSendRequest($request, [System.DirectoryServices.Protocols.PartialResultProcessing]::NoPartialResultSupport, $null, $null), $request))
            $index++
            if ($index % 1000 -eq 0) { Write-Progress -Activity $Name -Status "$index of $($Requests.Count) requests" -PercentComplete (100 * $index / $Requests.Count) }
            continue
        }

        $entry = $pending.Dequeue()
        $request = $entry[1]
        $members = $request -is [System.DirectoryServices.Protocols.ModifyRequest] -and $request.Modifications[0].Name -eq 'member'
        $count = 1
        if ($members) { $count = $request.Modifications[0].Count }
        $failure = $null
        try { [void] $Connection.EndSendRequest($entry[0]) } catch { $failure = Get-LabException $_.Exception }
        if ($null -eq $failure) { $done += $count; continue }
        if ($failure -isnot [System.DirectoryServices.Protocols.DirectoryOperationException]) { throw $failure }
        if ($failure.Response.ResultCode -eq 'EntryAlreadyExists' -and $request -is [System.DirectoryServices.Protocols.AddRequest]) { $existing += $count; continue }

        $attempts = [System.Collections.Generic.List[object[]]]::new()
        if ($count -gt 1) {
            foreach ($member in $request.Modifications[0].GetValues([string])) {
                try {
                    [void] $Connection.SendRequest((New-LabMemberRequest -GroupDn $request.DistinguishedName -Members $member))
                    $done++
                }
                catch { $attempts.Add([object[]] @("$($request.DistinguishedName) <- $member", (Get-LabException $_.Exception))) }
            }
        }
        else {
            $attempts.Add([object[]] @($request.DistinguishedName, $failure))
        }
        foreach ($attempt in $attempts) {
            $problem = $attempt[1]
            if ($problem -isnot [System.DirectoryServices.Protocols.DirectoryOperationException]) { throw $problem }
            $code = [string] $problem.Response.ResultCode
            $failed++
            $failures[$code] = 1 + $(if ($failures.ContainsKey($code)) { $failures[$code] } else { 0 })
            if ($warnings -lt 25) {
                $message = $problem.Response.ErrorMessage
                if (-not $message) { $message = $problem.Message }
                Write-Warning "${Name}: $($attempt[0]): $code - $message"
                $warnings++
                if ($warnings -eq 25) { Write-Warning "${Name}: further failures are counted, not shown." }
            }
        }
    }
    Write-Progress -Activity $Name -Completed

    [pscustomobject] @{
        Phase = $Name
        Planned = $planned
        Done = $done
        Existing = $existing
        Failed = $failed
        Seconds = [Math]::Round($clock.Elapsed.TotalSeconds, 1)
        Failures = (@(foreach ($pair in $failures.GetEnumerator()) { "$($pair.Key) x$($pair.Value)" }) -join ', ')
    }
}

#endregion

$requestList = 'System.Collections.Generic.List[System.DirectoryServices.Protocols.DirectoryRequest]'

$computerTop = $ComputerOU
if ($computerTop -and ($computerTop -eq $UserOU -or $computerTop -eq $GroupOU)) { throw 'The computers need a top unit of their own, apart from the accounts and the groups. Leave -ComputerOU out to create no computers.' }

if ($Remove) {
    $tops = @($UserOU, $GroupOU, $computerTop | Where-Object { $_ } | Select-Object -Unique)
    $directory = Connect-LabDirectory -ServerName $Server
    try {
        foreach ($top in $tops) { if (-not (Test-LabEntry $directory.Connection $top)) { throw "The organizational unit '$top' does not exist on $($directory.Server)." } }

        $seen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
        foreach ($top in $tops) { [void] $seen.Add($top) }
        $leaves = New-Object $requestList
        $units = [System.Collections.Generic.List[object]]::new()
        foreach ($top in $tops) {
            foreach ($entry in (Find-LabEntry $directory.Connection $top "(adminDescription=$Marker)")) {
                if (-not $seen.Add($entry[0])) { continue }
                if ($entry[1] -eq 'organizationalUnit') { $units.Add([pscustomobject] @{ Dn = $entry[0]; Depth = ($entry[0] -split '(?<!\\),').Count }) }
                else { $leaves.Add([System.DirectoryServices.Protocols.DeleteRequest]::new($entry[0])) }
            }
        }

        $results = [System.Collections.Generic.List[object]]::new()
        if ($leaves.Count -gt 0 -and $PSCmdlet.ShouldProcess("$($leaves.Count) marked accounts, computers and groups below $($tops -join '; ')", 'Remove')) {
            $results.Add((Invoke-LabPhase $directory.Connection 'Accounts, computers and groups' $leaves $null $ThrottleLimit))
        }
        if ($units.Count -gt 0 -and $PSCmdlet.ShouldProcess("$($units.Count) marked organizational units below $($tops -join '; ')", 'Remove')) {
            $requests = New-Object $requestList
            $barriers = [System.Collections.Generic.HashSet[int]]::new()
            $depth = 0
            foreach ($unit in ($units | Sort-Object Depth -Descending)) {
                if ($unit.Depth -ne $depth) { [void] $barriers.Add($requests.Count); $depth = $unit.Depth }
                $requests.Add([System.DirectoryServices.Protocols.DeleteRequest]::new($unit.Dn))
            }
            $results.Add((Invoke-LabPhase $directory.Connection 'Organizational units' $requests $barriers $ThrottleLimit))
        }
        return [pscustomobject] @{ Found = $leaves.Count + $units.Count; Leaves = $leaves.Count; Units = $units.Count; Results = $results }
    }
    finally {
        $directory.Connection.Dispose()
    }
}

$prefix = $GroupPrefix
if ($prefix -and -not $prefix.EndsWith('-')) { $prefix += '-' }

$options = @{
    GroupPrefix = $prefix
    PrivilegedTag = $PrivilegedTag.ToUpperInvariant()
    EmployeeCount = $EmployeeCount
    Seed = $Seed
}

if ($PlanOnly) {
    $options.UserTop = 'OU=Users,DC=example,DC=com'
    $options.GroupTop = 'OU=Groups,DC=example,DC=com'
    $options.ComputerTop = $null
    if ($computerTop) { $options.ComputerTop = 'OU=Computers,DC=example,DC=com' }
    $options.Domain = 'example.com'
    if ($UpnSuffix) { $options.Domain = $UpnSuffix }
    $planner = [LabPlanner]::new($options, $Catalog)
    $planner.Build()
    return [pscustomobject] @{
        Summary = [pscustomobject] $planner.Summary
        Units = $planner.Units
        Accounts = $planner.Accounts
        Computers = $planner.Computers
        Groups = $planner.Groups
        Adversaries = $planner.Adversaries
    }
}

if ($UserOU -eq $GroupOU) { throw 'The groups need a top unit of their own, apart from the accounts.' }

$directory = Connect-LabDirectory -ServerName $Server
try {
    foreach ($top in @($UserOU, $GroupOU, $computerTop) | Where-Object { $_ }) {
        if (-not (Test-LabEntry $directory.Connection $top)) { throw "The organizational unit '$top' does not exist on $($directory.Server)." }
    }

    $options.UserTop = $UserOU
    $options.GroupTop = $GroupOU
    $options.ComputerTop = $computerTop
    $options.Domain = $directory.DomainDns
    if ($UpnSuffix) { $options.Domain = $UpnSuffix }
    $domain = $options.Domain

    $plainPassword = $null
    if ($Password) { $plainPassword = [System.Net.NetworkCredential]::new('', $Password).Password }
    $randomBytes = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $passwordBuffer = [byte[]]::new(24)
    $passwordCharacters = '0123456789!#%+-=?@_~'

    Write-Verbose "Planning below $UserOU and $GroupOU$(if ($computerTop) { " and $computerTop" } else { ', without computers' }) on $($directory.Server)."
    $plan = [LabPlanner]::new($options, $Catalog)
    $plan.Build()
    $summary = [pscustomobject] $plan.Summary
    Write-Verbose "Plan: $($summary.Objects) objects, $($summary.Relationships) relationships."

    $results = [System.Collections.Generic.List[object]]::new()

    if ($PSCmdlet.ShouldProcess("$($plan.Units.Count) organizational units", 'Create')) {
        $requests = New-Object $requestList
        $barriers = [System.Collections.Generic.HashSet[int]]::new()
        $depth = 0
        foreach ($unit in ($plan.Units | Sort-Object Depth)) {
            if ($unit.Depth -ne $depth) { [void] $barriers.Add($requests.Count); $depth = $unit.Depth }
            $requests.Add((New-LabAddRequest $unit.Dn ([ordered] @{ objectClass = 'organizationalUnit'; description = $unit.Description; adminDescription = $Marker })))
        }
        $results.Add((Invoke-LabPhase $directory.Connection 'Organizational units' $requests $barriers $ThrottleLimit))
    }

    foreach ($set in @(@('User accounts', $plan.Accounts), @('Computers', $plan.Computers))) {
        if ($set[1].Count -eq 0) { continue }
        if (-not $PSCmdlet.ShouldProcess("$($set[1].Count) $($set[0].ToLowerInvariant())", 'Create')) { continue }
        $requests = New-Object $requestList
        foreach ($account in $set[1]) {
            if ($account.IsComputer) {
                $attributes = [ordered] @{
                    objectClass = 'computer'; sAMAccountName = $account.Sam; description = $account.Description
                    dNSHostName = ($account.Sam.TrimEnd('$') + '.' + $domain).ToLowerInvariant()
                    operatingSystem = $account.OperatingSystem; operatingSystemVersion = $account.OperatingSystemVersion; managedBy = $account.ManagedByDn
                    userAccountControl = [string] (4096 -bor $(if ($account.Enabled) { 0 } else { 2 }))
                }
                $accountPassword = $null
            }
            else {
                $country = $plan.CountryByCode[$account.Country]
                $control = 512 -bor $(if ($account.Enabled) { 0 } else { 2 }) -bor $(if ($account.PasswordNeverExpires) { 65536 } else { 0 })
                $attributes = [ordered] @{
                    objectClass = 'user'; sAMAccountName = $account.Sam; userPrincipalName = "$($account.Sam)@$domain"
                    displayName = $account.DisplayName; givenName = $account.GivenName; sn = $account.Surname; description = $account.Description
                    title = $account.Title; department = $account.Department; company = $account.Company
                    physicalDeliveryOfficeName = $account.City; l = $account.City; employeeID = $account.EmployeeId; employeeType = $account.EmployeeType
                    mail = $(if ($account.Kind -notin 'Service', 'Admin', 'BreakGlass' -and $account.Sam -notlike 'svc-*') { "$($account.Sam)@$domain" })
                    c = $country.Code; co = $country.Name; countryCode = [string] $country.Number
                    accountExpires = $(if ($account.AccountExpires -gt 0) { [string] $account.AccountExpires })
                    userAccountControl = [string] $control
                }
                $accountPassword = $plainPassword
            }
            if (-not $accountPassword) {
                $randomBytes.GetBytes($passwordBuffer)
                $accountPassword = 'Qz' + (-join @(foreach ($byte in $passwordBuffer) { $passwordCharacters[$byte % $passwordCharacters.Length] }))
            }
            $attributes.unicodePwd = [System.Text.Encoding]::Unicode.GetBytes('"' + $accountPassword + '"')
            $attributes.adminDescription = $Marker
            $requests.Add((New-LabAddRequest $account.Dn $attributes))
        }
        $results.Add((Invoke-LabPhase $directory.Connection $set[0] $requests $null $ThrottleLimit))
    }

    if ($PSCmdlet.ShouldProcess("$($plan.Groups.Count) groups", 'Create')) {
        $groupTypes = @{ Global = 2; DomainLocal = 4; Universal = 8 }
        $requests = New-Object $requestList
        foreach ($group in $plan.Groups) {
            $type = $groupTypes[$group.Scope]
            if ($group.Category -eq 'Security') { $type = $type -bor [int]::MinValue }
            $requests.Add((New-LabAddRequest $group.Dn ([ordered] @{
                            objectClass = 'group'; sAMAccountName = $group.Sam; groupType = [string] $type; displayName = $group.DisplayName
                            description = $group.Description; managedBy = $group.ManagedByDn; mail = $group.Mail; adminDescription = $Marker
                        })))
        }
        $results.Add((Invoke-LabPhase $directory.Connection 'Groups' $requests $null $ThrottleLimit))
    }

    if ($PSCmdlet.ShouldProcess("$($summary.Managers) user accounts", 'Set the manager of')) {
        $requests = New-Object $requestList
        foreach ($account in $plan.Accounts) {
            if ($account.ManagerDn) {
                $requests.Add([System.DirectoryServices.Protocols.ModifyRequest]::new($account.Dn, [System.DirectoryServices.Protocols.DirectoryAttributeOperation]::Replace, 'manager', [object[]] @($account.ManagerDn)))
            }
        }
        $results.Add((Invoke-LabPhase $directory.Connection 'Managers' $requests $null $ThrottleLimit))
    }

    if ($PSCmdlet.ShouldProcess("$($summary.Memberships) memberships in $($plan.Groups.Count) groups", 'Add')) {
        $requests = New-Object $requestList
        foreach ($group in $plan.Groups) {
            for ($offset = 0; $offset -lt $group.Members.Count; $offset += $MemberBatchSize) {
                $requests.Add((New-LabMemberRequest -GroupDn $group.Dn -Members $group.Members.GetRange($offset, [Math]::Min($MemberBatchSize, $group.Members.Count - $offset)).ToArray()))
            }
        }
        $results.Add((Invoke-LabPhase $directory.Connection 'Memberships' $requests $null $ThrottleLimit))
    }

    [pscustomobject] @{ Summary = $summary; Adversaries = $plan.Adversaries; Results = $results }
}
finally {
    $directory.Connection.Dispose()
}