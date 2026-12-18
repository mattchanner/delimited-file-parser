# Validation

Converting a value to the right type is the first check. Validators add more: a range for a number, a pattern for a
code, a list of allowed values, or a rule of your own.

## How validation works

For each field in a row, in this order:

1. **Empty?** If the field is empty and the property is `[RequiredField]`, the row gets a `… is required` error and the
   field goes no further. If it's empty and not required, validators are skipped and the empty value is
   [converted](types-and-conversions.md#empty-values) as usual.
2. **Validators.** Every validator on the property checks the field's text, and every failure is reported, so a value
   that breaks two rules gets two errors.
3. **Conversion.** Only a value that passed all its validators is converted and set on the property. A value that failed
   leaves the property at its default.

Validators see the raw text, before conversion. A number validator given text that isn't a number lets it through, and
the conversion reports it instead, so the person fixing the file sees one clear error rather than two.

## Numeric ranges

`[NumericValidator]` sets a minimum, a maximum or both. Either bound can be left out:

```csharp
[NumericValidator(minValue: 0)]
public decimal? BodyWeight { get; set; }

[NumericValidator(minValue: 0, maxValue: 24)]
public decimal? SleepHours { get; set; }
```

The bounds are inclusive. Values are read with the parser's [culture](types-and-conversions.md#cultures). The errors
name the column and the bound:

```text
Column Body Weight cannot have a value less than 0
Column SleepHours cannot have a value greater than 24
```

## Patterns

`[RegexValidator]` checks the text against a regular expression and reports your own message when it doesn't match:

```csharp
[RegexValidator(@"^[A-Z]{2}\d{4}$", "Product codes are two capital letters and four digits, such as AB1234")]
public string? ProductCode { get; set; }
```

Two things to know:

- A regular expression matches **anywhere** in the text unless you anchor it. Without `^` and `$`, the pattern above
  would accept `xxAB1234yy`.
- The pattern is compiled with `RegexOptions.IgnorePatternWhitespace`, so spaces in it are ignored. Match a space with
  `\s`, `[ ]` or `\ `.

## Allowed values

`[AllowedValues]` accepts only the values listed, ignoring case:

```csharp
[AllowedValues("Small", "Medium", "Large")]
public string? Size { get; set; }
```

```text
Value must be one of Small, Medium, Large
```

The property gets the text as it appears in the file, so `small` stays `small`. For a property that should only hold
the listed spellings, normalise it after reading.

## Writing your own validator

A validator is two small classes: an attribute that derives from <xref:DelimitedFileParser.Attributes.ValidatorAttribute>,
and an <xref:DelimitedFileParser.Validation.IFieldValidator> that does the checking.

```csharp
using DelimitedFileParser.Attributes;
using DelimitedFileParser.Validation;

/// <summary> Requires a value to start with a capital letter </summary>
public sealed class StartsWithCapitalAttribute : ValidatorAttribute
{
    public override IFieldValidator CreateValidator() => new Validator();

    private sealed class Validator : IFieldValidator
    {
        public bool Validate(string fieldValue, FieldValidationContext context, ICollection<string> errorCollector)
        {
            if (char.IsUpper(fieldValue[0]))
            {
                return true;
            }

            errorCollector.Add($"{context.ColumnName} should start with a capital letter, but was {fieldValue}");
            return false;
        }
    }
}
```

Use it like any other validator:

```csharp
public class Animal
{
    [RequiredField]
    [StartsWithCapital]
    public string? Name { get; set; }
}
```

- `Validate` is only called for non-empty values, so `fieldValue[0]` is safe.
- Return `false` and add at least one message when the value is invalid. The message is shown as it is, so write it for
  the person who will fix the file.
- <xref:DelimitedFileParser.Validation.FieldValidationContext> gives you the column name, the property name and the
  culture the file is read with. Use the culture when your rule parses numbers or dates.
- `CreateValidator` is called once, when the parser is built, and the validator is then shared by every row and every
  thread that uses the parser. Keep it free of state that changes.
