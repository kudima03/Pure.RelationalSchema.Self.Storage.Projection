using Pure.Collections.Generic;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Tables;
using Pure.RelationalSchema.Storage;
using Pure.RelationalSchema.Storage.Abstractions;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Self.Storage.Projection;

internal sealed record ForeignKeyToColumnsProjection : IRow
{
    public ForeignKeyToColumnsProjection(
        IString referenceToForeignKey,
        INumber<int> position,
        IString referencingColumn,
        IString referencedColumn
    )
        : this(
            referenceToForeignKey,
            position,
            referencingColumn,
            referencedColumn,
            new ForeignKeysToColumnsTable().Columns
        )
    { }

    public ForeignKeyToColumnsProjection(
        IString referenceToForeignKey,
        INumber<int> position,
        IString referencingColumn,
        IString referencedColumn,
        IEnumerable<IColumn> columns
    )
        : this(
            new Dictionary<IColumn, IColumn, ICell>(
                columns,
                column => column,
                column => new CellSwitch<IColumn>(
                    column,
                    [
                        new KeyValuePair<IColumn, ICell>(
                            new ReferenceToForeignKeyColumn(),
                            new Cell(referenceToForeignKey)
                        ),
                        new KeyValuePair<IColumn, ICell>(
                            new PositionColumn(),
                            new Cell(new String(position))
                        ),
                        new KeyValuePair<IColumn, ICell>(
                            new ReferencingColumnColumn(),
                            new Cell(referencingColumn)
                        ),
                        new KeyValuePair<IColumn, ICell>(
                            new ReferencedColumnColumn(),
                            new Cell(referencedColumn)
                        ),
                    ],
                    x => new ColumnHash(x)
                ),
                column => new ColumnHash(column)
            )
        )
    { }

    private ForeignKeyToColumnsProjection(IReadOnlyDictionary<IColumn, ICell> cells)
    {
        Cells = cells;
    }

    public IReadOnlyDictionary<IColumn, ICell> Cells { get; }

    public bool Equals(ForeignKeyToColumnsProjection? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
