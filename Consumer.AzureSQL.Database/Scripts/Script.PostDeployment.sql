/*
Post-Deployment Script
Seeds the lookup and rule tables. Each data script adds only the rows that are missing,
so values changed in a deployed database are kept.
*/
:r ..\Data\S1EdgeType.Data.sql
GO
:r ..\Data\S1EdgeRule.Data.sql
GO
:r ..\Data\S1NodeRule.Data.sql
GO
