# PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueKind enum

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Analysis/ValueKind.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/ValueKind.cs#L7)

What a single property value holds, judged by its content rather than by the type it arrives in: a string that holds a date counts as a date.

```csharp
public enum ValueKind
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="null"></a>`Null` | `0` | No value. |
| <a id="empty"></a>`Empty` | `1` | A string without any character. |
| <a id="boolean"></a>`Boolean` | `2` | True or false. |
| <a id="integer"></a>`Integer` | `3` | A whole number within the range of a 64-bit signed integer. |
| <a id="decimal"></a>`Decimal` | `4` | A number with an exact count of decimal places, or a whole number beyond 64 bits. |
| <a id="float"></a>`Float` | `5` | A binary floating-point number. |
| <a id="date"></a>`Date` | `6` | A calendar date without a time of day. |
| <a id="datetime"></a>`DateTime` | `7` | A date with a time of day. |
| <a id="time"></a>`Time` | `8` | A time of day or a duration. |
| <a id="guid"></a>`Guid` | `9` | A globally unique identifier. |
| <a id="binary"></a>`Binary` | `10` | A sequence of bytes. |
| <a id="text"></a>`Text` | `11` | Text that is none of the other kinds. |
| <a id="json"></a>`Json` | `12` | A JSON object or array, delivered as text or as a nested structure. |
| <a id="array"></a>`Array` | `13` | Several values delivered as one property. |
