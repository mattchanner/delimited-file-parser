# Types and conversions

Every field in a file is text. The parser converts it to the type of the property it maps to, and reports a field error
when it can't.

## Supported types

| Property type | Accepts |
| --- | --- |
| `string` | Anything, as it appears in the file |
| `bool`, `bool?` | `true`, `false`, `yes` and `no`, in any case |
| `int`, `int?` | Whole numbers, with an optional sign and thousands separators |
| `decimal`, `decimal?` | Numbers, with optional thousands separators, exponent and currency symbol |
| `double`, `double?` | Numbers, with optional thousands separators and exponent |
| `DateTime`, `DateTime?` | Any date and time format the culture accepts, or an exact format you give |
| `Guid`, `Guid?` | GUIDs in any standard format, or one format you choose |

Unquoted fields have spaces trimmed before conversion. Numbers and dates are read with the
[culture](#cultures) set for the parser.

Any other property type makes `MapFromAttributes` throw an <xref:DelimitedFileParser.UnsupportedPropertyTypeException>.
Mark the property `[IgnoreField]` if it shouldn't come from the file.

## Empty values

What an empty field becomes depends on the property type:

| Property type | Empty field |
| --- | --- |
| `string` | an empty string, `""` |
| Nullable value type, such as `int?` | `null` |
| Non-nullable value type, such as `int` | a conversion error, because there is no value to give it |

That is why nullable types are recommended for value type properties: they tell you that a value was missing, where `0`
or `false` could be a real value or a missing one. If the value must be there, add [`[RequiredField]`](mapping-records.md#required-fields),
which reports `Name is required` instead of a conversion error.

## When a value won't convert

The row comes back with a field error naming the column and the value, and the property keeps its default. The other
properties of the row are still filled in:

```text
Line 3, Body Weight: Decimal field conversion failed, field value was lots
```

## Custom conversions

`[FieldConverter]` changes how one property is read:

| Conversion type | Property type | Format |
| --- | --- | --- |
| `ConversionType.Date` | `DateTime`, `DateTime?` | An exact [date format](https://learn.microsoft.com/dotnet/standard/base-types/custom-date-and-time-format-strings). Any time of day is dropped. |
| `ConversionType.DateTime` | `DateTime`, `DateTime?` | An exact date and time format |
| `ConversionType.Guid` | `Guid`, `Guid?` | One [GUID format](https://learn.microsoft.com/dotnet/api/system.guid.tostring#system-guid-tostring(system-string)): `N`, `D`, `B`, `P` or `X` |

```csharp
public class Delivery
{
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? DeliveredOn { get; set; }

    [FieldConverter(ConversionType.DateTime, "yyyy-MM-dd HH:mm")]
    public DateTime? ScannedAt { get; set; }

    [FieldConverter(ConversionType.Guid, "N")]
    public Guid ParcelId { get; set; }
}
```

The error for a value in the wrong format includes the format, which is rarely what you want to show to someone fixing a
spreadsheet. A third argument gives the format to show instead:

```csharp
[FieldConverter(ConversionType.Date, "dd/MM/yyyy", "DD/MM/YYYY")]
public DateTime? DeliveredOn { get; set; }
```

```text
Date time conversion failed for column with an expected format of DD/MM/YYYY, field value was 2024-05-01
```

Using a conversion with the wrong property type, such as `ConversionType.Date` on a `string`, makes `MapFromAttributes`
throw an <xref:DelimitedFileParser.InvalidConversionTypeException>.

> [!NOTE]
> In a format, `/` and `:` stand for the culture's date and time separators. With a German culture, `dd/MM/yyyy`
> expects `31.12.2025`. To require a literal slash whatever the culture, quote it: `dd'/'MM'/'yyyy`.

## Cultures

Numbers and dates are written differently around the world: `1,234.5` in the UK is `1.234,5` in Germany, and
`03/04/2025` is the 3rd of April in one country and the 4th of March in another. The parser uses one culture for a
whole file, chosen in this order:

1. `WithCulture` on the builder:

   ```csharp
   var parser = DelimitedInputBuilder
       .For<Reading>()
       .MapFromAttributes()
       .WithCulture(CultureInfo.GetCultureInfo("de-DE"))
       .Build();
   ```

2. `[Culture]` on the record class. An empty name means the invariant culture:

   ```csharp
   [Culture("de-DE")]
   public class Reading { /* ... */ }
   ```

3. Otherwise, `CultureInfo.CurrentCulture` at the moment you start reading.

The third option means the same file can be read differently on two servers. If your files come in a known format, fix
the culture with one of the first two. Files from people in many countries are better handled with an exact
`[FieldConverter]` format for dates, plus a culture for numbers.

The culture only affects reading values. Error messages come from the library's resources and are in English.
