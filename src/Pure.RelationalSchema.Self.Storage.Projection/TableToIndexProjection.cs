using Pure.Collections.Generic;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Tables;
using Pure.RelationalSchema.Storage;
using Pure.RelationalSchema.Storage.Abstractions;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Self.Storage.Projection;

internal sealed record TableToIndexProjection : IRow
{
    public TableToIndexProjection(IGuid referenceToIndex, IGuid referenceToTable)
        : this(new String(referenceToIndex), new String(referenceToTable)) { }

    public TableToIndexProjection(IString referenceToIndex, IString referenceToTable)
        : this(referenceToIndex, referenceToTable, new TablesToIndexesTable().Columns) { }

    public TableToIndexProjection(
        IString referenceToIndex,
        IString referenceToTable,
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
                            new ReferenceToTableColumn(),
                            new Cell(referenceToTable)
                        ),
                    ],
                    column => new ColumnHash(column)
                ),
                column => new ColumnHash(column)
            )
        )
    { }

    private TableToIndexProjection(IReadOnlyDictionary<IColumn, ICell> cells)
    {
        Cells = cells;
    }

    public IReadOnlyDictionary<IColumn, ICell> Cells { get; }

    public bool Equals(TableToIndexProjection? other)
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
