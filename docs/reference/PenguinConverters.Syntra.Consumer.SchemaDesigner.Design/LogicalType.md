# PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.LogicalType enum

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Design](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Design/LogicalType.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/LogicalType.cs#L6)

A data type recommended for a property, named without reference to any target system.

```csharp
public enum LogicalType
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="boolean"></a>`Boolean` | `0` | True or false. |
| <a id="integer32"></a>`Integer32` | `1` | A whole number of 32 bits. |
| <a id="integer64"></a>`Integer64` | `2` | A whole number of 64 bits. |
| <a id="decimal"></a>`Decimal` | `3` | A number with a fixed count of digits and decimal places. |
| <a id="float"></a>`Float` | `4` | A binary floating-point number of double precision. |
| <a id="date"></a>`Date` | `5` | A calendar date. |
| <a id="timestamp"></a>`Timestamp` | `6` | A date and time without an offset from UTC. |
| <a id="timestampwithoffset"></a>`TimestampWithOffset` | `7` | A date and time that keeps its offset from UTC. |
| <a id="time"></a>`Time` | `8` | A time of day. |
| <a id="uuid"></a>`Uuid` | `9` | A globally unique identifier. |
| <a id="binary"></a>`Binary` | `10` | A sequence of bytes. |
| <a id="text"></a>`Text` | `11` | Text. |
