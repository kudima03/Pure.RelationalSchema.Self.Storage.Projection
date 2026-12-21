using Pure.Collections.Generic;
using Pure.Primitives.Abstractions.Guid;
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

internal sealed record IndexToColumnsProjection : IRow
{
    public IndexToColumnsProjection(
        IGuid referenceToIndex,
        IGuid referenceToColumn,
        INumber<int> position
    )
        : this(new String(referenceToIndex), new String(referenceToColumn), position) { }

    public IndexToColumnsProjection(
        IString referenceToIndex,
        IString referenceToColumn,
        INumber<int> position
    )
        : this(
            referenceToIndex,
            referenceToColumn,
            position,
            new IndexesToColumnsTable().Columns
        )
    { }

    public IndexToColumnsProjection(
        IString referenceToIndex,
        IString referenceToColumn,
        INumber<int> position,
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
                            new ReferenceToIndexColumn(),
                            new Cell(referenceToIndex)
                        ),
                        new KeyValuePair<IColumn, ICell>(
                            new ReferenceToColumnColumn(),
                            new Cell(referenceToColumn)
                        ),
                        new KeyValuePair<IColumn, ICell>(
                            new PositionColumn(),
                            new Cell(new String(position))
                        ),
                    ],
                    column => new ColumnHash(column)
                ),
                column => new ColumnHash(column)
            )
        )
    { }

    private IndexToColumnsProjection(IReadOnlyDictionary<IColumn, ICell> cells)
    {
        Cells = cells;
    }

    public IReadOnlyDictionary<IColumn, ICell> Cells { get; }

    public bool Equals(IndexToColumnsProjection? other)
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
