using System.Data;
using System.Globalization;
using Pure.HashCodes;
using Pure.Primitives.Bool;
using Pure.Primitives.String.Operations;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Tables;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.HashCodes;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation;
using Pure.RelationalSchema.Storage.PostgreSQL.Insertion;
using Pure.RelationalSchema.Storage.PostgreSQL.Querying;
using ModelColumn = Pure.RelationalSchema.Column.Column;
using ModelForeignKey = Pure.RelationalSchema.ForeignKey.ForeignKey;
using ModelIndex = Pure.RelationalSchema.Index.Index;
using ModelSchema = Pure.RelationalSchema.Schema.Schema;
using ModelTable = Pure.RelationalSchema.Table.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Self.Storage.Projection.Tests;

public sealed record SchemaProjectionTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public SchemaProjectionTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void CreateInsertableRows()
    {
        PostgreSqlStoredSchemaDataSetWithInsertedRows a =
            new PostgreSqlStoredSchemaDataSetWithInsertedRows(
                new PostgreSqlStoredSchemaDataSet(
                    new PostgreSqlCreatedSchema(
                        new RelationalSchemaSchema(),
                        _fixture.Connection
                    ),
                    _fixture.Connection
                ),
                new SchemaProjection(new RelationalSchemaSchema())
            );

        Assert.Equal(141, a.Sum(x => x.Value.Count()));
    }

    [Fact]
    public void ProduceCorrectGroupingTables()
    {
        ISchema schema = new RelationalSchemaSchema();
        Assert.True(
            new DeterminedHash(schema.Tables.Select(x => new TableHash(x))).SequenceEqual(
                new DeterminedHash(
                    new SchemaProjection(schema)
                        .Select(x => x.Key)
                        .Select(x => new TableHash(x))
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectColumnTypesRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        Assert.Equal(
            schema
                .Tables.SelectMany(x => x.Columns)
                .Select(x => x.Type)
                .DistinctBy(x => new HexString(new ColumnTypeHash(x)).TextValue)
                .Count(),
            new SchemaProjection(schema)
                .Single(x =>
                    new TableHash(x.Key).SequenceEqual(
                        new TableHash(new ColumnTypesTable())
                    )
                )
                .Select(x => new RowHash(x))
                .Count()
        );
    }

    [Fact]
    public void ProduceCorrectColumnsInColumnTypesRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new ColumnTypesTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectColumnsInColumnsRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new ColumnsTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectColumnsRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new ColumnsTable()))
        );

        Assert.Equal(
            schema
                .Tables.SelectMany(x => x.Columns)
                .DistinctBy(x => new HexString(new ColumnHash(x)).TextValue)
                .Count(),
            projection.Count()
        );
    }

    [Fact]
    public void ProduceCorrectColumnsInIndexesRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new IndexesTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectIndexesRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new IndexesTable()))
        );

        Assert.Equal(
            schema
                .Tables.SelectMany(x => x.Indexes)
                .DistinctBy(x => new HexString(new IndexHash(x)).TextValue)
                .Count(),
            projection.Count()
        );
    }

    [Fact]
    public void ProduceCorrectColumnsInIndexesToColumnsRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new IndexesToColumnsTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectIndexesToColumnsRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new IndexesToColumnsTable()))
        );

        Assert.Equal(
            schema
                .Tables.SelectMany(x => x.Indexes)
                .DistinctBy(x => new HexString(new IndexHash(x)).TextValue)
                .Sum(x => x.Columns.Count()),
            projection.Count()
        );
    }

    [Fact]
    public void ProduceDistinctIndexesToColumnsRows()
    {
        IGrouping<ITable, IRow> projection = new SchemaProjection(
            new RelationalSchemaSchema()
        ).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new IndexesToColumnsTable()))
        );

        Assert.Equal(
            projection.Count(),
            projection.DistinctBy(x => new HexString(new RowHash(x)).TextValue).Count()
        );
    }

    [Fact]
    public void ProduceCorrectColumnsInTablesRows()
    {
        IGrouping<ITable, IRow> projection = new SchemaProjection(
            new RelationalSchemaSchema()
        ).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new TablesTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectTablesRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new TablesTable()))
        );

        Assert.Equal(schema.Tables.Count(), projection.Count());
    }

    [Fact]
    public void ProduceCorrectColumnsInTablesToColumnsRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new TablesToColumnsTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectTablesToColumnsRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new TablesToColumnsTable()))
        );

        Assert.Equal(schema.Tables.Sum(x => x.Columns.Count()), projection.Count());
    }

    [Fact]
    public void ProduceCorrectColumnsInTablesToIndexesRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new TablesToIndexesTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectTablesToIndexesRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new TablesToIndexesTable()))
        );

        Assert.Equal(schema.Tables.Sum(x => x.Indexes.Count()), projection.Count());
    }

    [Fact]
    public void ProduceCorrectColumnsInSchemasRows()
    {
        IGrouping<ITable, IRow> projection = new SchemaProjection(
            new RelationalSchemaSchema()
        ).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new SchemasTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectSchemasRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new SchemasTable()))
        );

        _ = Assert.Single(projection);
    }

    [Fact]
    public void ProduceCorrectColumnsInForeignKeysRows()
    {
        IGrouping<ITable, IRow> projection = new SchemaProjection(
            new RelationalSchemaSchema()
        ).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new ForeignKeysTable()))
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectForeignKeysRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(new ForeignKeysTable()))
        );

        Assert.Equal(schema.ForeignKeys.Count(), projection.Count());
    }

    [Fact]
    public void ProduceCorrectColumnsInForeignKeysToColumnsRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(
                new TableHash(new ForeignKeysToColumnsTable())
            )
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectForeignKeysToColumnsRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(
                new TableHash(new ForeignKeysToColumnsTable())
            )
        );

        Assert.Equal(
            schema.ForeignKeys.Sum(x => x.ReferencingColumns.Count()),
            projection.Count()
        );
    }

    [Fact]
    public void ProduceCorrectColumnsInSchemasToForeignKeysRows()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(
                new TableHash(new SchemasToForeignKeysTable())
            )
        );

        Assert.True(
            projection.All(row =>
                new DeterminedHash(
                    row.Cells.Keys.Select(column => new ColumnHash(column))
                ).SequenceEqual(
                    new DeterminedHash(
                        projection.Key.Columns.Select(column => new ColumnHash(column))
                    )
                )
            )
        );
    }

    [Fact]
    public void ProduceCorrectSchemasToForeignKeysRowsCount()
    {
        ISchema schema = new RelationalSchemaSchema();
        IGrouping<ITable, IRow> projection = new SchemaProjection(schema).Single(x =>
            new TableHash(x.Key).SequenceEqual(
                new TableHash(new SchemasToForeignKeysTable())
            )
        );

        Assert.Equal(schema.ForeignKeys.Count(), projection.Count());
    }

    [Fact]
    public void ProduceSeparateIndexesForDifferentColumnsOrder()
    {
        IColumn userId = new ModelColumn(new String("user_id"), new UuidColumnType());
        IColumn groupId = new ModelColumn(new String("group_id"), new UuidColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s1"),
                    [
                        new ModelTable(
                            new String("membership"),
                            [userId, groupId],
                            [
                                new ModelIndex(new False(), [userId, groupId]),
                                new ModelIndex(new False(), [groupId, userId]),
                            ]
                        ),
                    ],
                    []
                )
            ),
        ];

        Assert.Equal(["user_id,group_id", "group_id,user_id"], TableIndexes(projection));
        Assert.Equal(2, Rows(projection, new IndexesTable()).Count());
        Assert.Equal(4, Rows(projection, new IndexesToColumnsTable()).Count());
    }

    [Fact]
    public void ProduceSeparateIndexesForDifferentUniqueness()
    {
        IColumn userId = new ModelColumn(new String("user_id"), new UuidColumnType());
        IColumn groupId = new ModelColumn(new String("group_id"), new UuidColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s1"),
                    [
                        new ModelTable(
                            new String("membership"),
                            [userId, groupId],
                            [
                                new ModelIndex(new True(), [userId, groupId]),
                                new ModelIndex(new False(), [userId, groupId]),
                            ]
                        ),
                    ],
                    []
                )
            ),
        ];

        Assert.Equal(["user_id,group_id", "user_id,group_id"], TableIndexes(projection));
        Assert.Equal(
            ["true", "false"],
            Rows(projection, new TablesToIndexesTable())
                .Select(x => x.Cells[new ReferenceToIndexColumn()].Value.TextValue)
                .Select(indexId =>
                    Rows(projection, new IndexesTable())
                        .Single(x =>
                            x.Cells[new UuidColumn()].Value.TextValue == indexId
                        )
                        .Cells[new IsUniqueColumn()]
                        .Value.TextValue.ToLowerInvariant()
                )
        );
    }

    [Fact]
    public void ProduceSingleIndexForSameOrderedColumnsInSeveralTables()
    {
        IColumn userId = new ModelColumn(new String("user_id"), new UuidColumnType());
        IColumn groupId = new ModelColumn(new String("group_id"), new UuidColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s1"),
                    [
                        new ModelTable(
                            new String("membership"),
                            [userId, groupId],
                            [new ModelIndex(new False(), [userId, groupId])]
                        ),
                        new ModelTable(
                            new String("invitation"),
                            [userId, groupId],
                            [new ModelIndex(new False(), [userId, groupId])]
                        ),
                    ],
                    []
                )
            ),
        ];

        Assert.Equal(["user_id,group_id", "user_id,group_id"], TableIndexes(projection));
        _ = Assert.Single(Rows(projection, new IndexesTable()));
        Assert.Equal(2, Rows(projection, new IndexesToColumnsTable()).Count());
    }

    [Fact]
    public void ProduceSeparateForeignKeysForDifferentColumnsPairing()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        IColumn y = new ModelColumn(new String("y"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a, b], []);
        ITable child = new ModelTable(new String("child"), [x, y], []);
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s2"),
                    [parent, child],
                    [
                        new ModelForeignKey(child, [x, y], parent, [a, b]),
                        new ModelForeignKey(child, [x, y], parent, [b, a]),
                    ]
                )
            ),
        ];

        Assert.Equal(["x,y->a,b", "x,y->b,a"], SchemaForeignKeys(projection));
        Assert.Equal(2, Rows(projection, new ForeignKeysTable()).Count());
    }

    [Fact]
    public void ProduceSeparateForeignKeysForDifferentReferencingColumnsOrder()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        IColumn y = new ModelColumn(new String("y"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a, b], []);
        ITable child = new ModelTable(new String("child"), [x, y], []);
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s2"),
                    [parent, child],
                    [
                        new ModelForeignKey(child, [x, y], parent, [a, b]),
                        new ModelForeignKey(child, [y, x], parent, [a, b]),
                    ]
                )
            ),
        ];

        Assert.Equal(["x,y->a,b", "y,x->a,b"], SchemaForeignKeys(projection));
        Assert.Equal(2, Rows(projection, new ForeignKeysTable()).Count());
    }

    [Fact]
    public void ProduceSeparateForeignKeysForSameColumnsPairingInDifferentOrder()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        IColumn y = new ModelColumn(new String("y"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a, b], []);
        ITable child = new ModelTable(new String("child"), [x, y], []);
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s2"),
                    [parent, child],
                    [
                        new ModelForeignKey(child, [x, y], parent, [a, b]),
                        new ModelForeignKey(child, [y, x], parent, [b, a]),
                    ]
                )
            ),
        ];

        Assert.Equal(["x,y->a,b", "y,x->b,a"], SchemaForeignKeys(projection));
        Assert.Equal(2, Rows(projection, new ForeignKeysTable()).Count());
    }

    [Fact]
    public void ProduceSingleForeignKeyForRepeatedForeignKey()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        IColumn y = new ModelColumn(new String("y"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a, b], []);
        ITable child = new ModelTable(new String("child"), [x, y], []);
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s2"),
                    [parent, child],
                    [
                        new ModelForeignKey(child, [x, y], parent, [a, b]),
                        new ModelForeignKey(child, [x, y], parent, [a, b]),
                    ]
                )
            ),
        ];

        Assert.Equal(["x,y->a,b", "x,y->a,b"], SchemaForeignKeys(projection));
        _ = Assert.Single(Rows(projection, new ForeignKeysTable()));
        Assert.Equal(2, Rows(projection, new ForeignKeysToColumnsTable()).Count());
    }

    [Fact]
    public void ProduceSeparateForeignKeysForDifferentTables()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a], []);
        ITable otherParent = new ModelTable(new String("other_parent"), [a], []);
        ITable child = new ModelTable(new String("child"), [x], []);
        ITable otherChild = new ModelTable(new String("other_child"), [x], []);
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s3"),
                    [parent, otherParent, child, otherChild],
                    [
                        new ModelForeignKey(child, [x], parent, [a]),
                        new ModelForeignKey(child, [x], otherParent, [a]),
                        new ModelForeignKey(otherChild, [x], parent, [a]),
                    ]
                )
            ),
        ];

        Assert.Equal(["x->a", "x->a", "x->a"], SchemaForeignKeys(projection));
        Assert.Equal(3, Rows(projection, new ForeignKeysTable()).Count());
    }

    [Fact]
    public void ThrowsExceptionOnMoreReferencedThanReferencingColumns()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a, b], []);
        ITable child = new ModelTable(new String("child"), [x], []);

        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            new SchemaProjection(
                new ModelSchema(
                    new String("s7"),
                    [parent, child],
                    [
                        new ModelForeignKey(child, [x], parent, [a]),
                        new ModelForeignKey(child, [x], parent, [a, b]),
                    ]
                )
            ).First()
        );

        Assert.Equal(
            "Foreign key has different numbers of referencing and referenced columns.",
            exception.Message
        );
    }

    [Fact]
    public void ThrowsExceptionOnMoreReferencingThanReferencedColumns()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        IColumn y = new ModelColumn(new String("y"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a], []);
        ITable child = new ModelTable(new String("child"), [x, y], []);

        _ = Assert.Throws<ArgumentException>(() =>
            new SchemaProjection(
                new ModelSchema(
                    new String("s8"),
                    [parent, child],
                    [new ModelForeignKey(child, [x, y], parent, [a])]
                )
            ).First()
        );
    }

    [Fact]
    public void ProduceTableColumnPositionsInColumnOrder()
    {
        IColumn c = new ModelColumn(new String("c"), new IntColumnType());
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s4"),
                    [new ModelTable(new String("t"), [c, a, b], [])],
                    []
                )
            ),
        ];

        IRow[] rows =
        [
            .. Rows(projection, new TablesToColumnsTable()).OrderBy(PositionOf),
        ];

        Assert.Equal([0, 1, 2], rows.Select(PositionOf));
        Assert.Equal(
            "c,a,b",
            ColumnNames(projection, rows, new ReferenceToColumnColumn())
        );
    }

    [Fact]
    public void ProduceSeparatePositionsForSharedColumnInSeveralTables()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s5"),
                    [
                        new ModelTable(new String("t1"), [a, b], []),
                        new ModelTable(new String("t2"), [b, a], []),
                    ],
                    []
                )
            ),
        ];

        Assert.Equal(2, Rows(projection, new ColumnsTable()).Count());
        Assert.Equal(
            ["t1:a,b", "t2:b,a"],
            Rows(projection, new SchemasToTablesTable())
                .Select(x => x.Cells[new ReferenceToTableColumn()].Value.TextValue)
                .Select(tableId =>
                    Rows(projection, new TablesTable())
                            .Single(x =>
                                x.Cells[new UuidColumn()].Value.TextValue == tableId
                            )
                            .Cells[new NameColumn()]
                            .Value.TextValue
                        + ":"
                        + OwnedColumns(
                            projection,
                            new TablesToColumnsTable(),
                            new ReferenceToTableColumn(),
                            tableId
                        )
                )
        );
    }

    [Fact]
    public void ProduceIndexColumnPositionsInColumnOrder()
    {
        IColumn userId = new ModelColumn(new String("user_id"), new UuidColumnType());
        IColumn groupId = new ModelColumn(new String("group_id"), new UuidColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s1"),
                    [
                        new ModelTable(
                            new String("membership"),
                            [userId, groupId],
                            [new ModelIndex(new False(), [groupId, userId])]
                        ),
                    ],
                    []
                )
            ),
        ];

        IRow[] rows =
        [
            .. Rows(projection, new IndexesToColumnsTable())
                .OrderBy(PositionOf),
        ];

        Assert.Equal([0, 1], rows.Select(PositionOf));
        Assert.Equal(
            "group_id,user_id",
            ColumnNames(projection, rows, new ReferenceToColumnColumn())
        );
    }

    [Fact]
    public void ProduceForeignKeyColumnPairsWithPositions()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IColumn x = new ModelColumn(new String("x"), new IntColumnType());
        IColumn y = new ModelColumn(new String("y"), new IntColumnType());
        ITable parent = new ModelTable(new String("parent"), [a, b], []);
        ITable child = new ModelTable(new String("child"), [x, y], []);
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s2"),
                    [parent, child],
                    [new ModelForeignKey(child, [y, x], parent, [b, a])]
                )
            ),
        ];

        IRow[] rows =
        [
            .. Rows(projection, new ForeignKeysToColumnsTable())
                .OrderBy(PositionOf),
        ];

        Assert.Equal([0, 1], rows.Select(PositionOf));
        Assert.Equal(
            "y,x",
            ColumnNames(projection, rows, new ReferencingColumnColumn())
        );
        Assert.Equal(
            "b,a",
            ColumnNames(projection, rows, new ReferencedColumnColumn())
        );
    }

    [Fact]
    public void ProduceUniquePositionsPerOwner()
    {
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(new RelationalSchemaSchema()),
        ];

        (ITable, IColumn)[] links =
        [
            (new TablesToColumnsTable(), new ReferenceToTableColumn()),
            (new IndexesToColumnsTable(), new ReferenceToIndexColumn()),
            (new ForeignKeysToColumnsTable(), new ReferenceToForeignKeyColumn()),
        ];

        Assert.All(
            links,
            link =>
                Assert.All(
                    Rows(projection, link.Item1)
                        .GroupBy(x => x.Cells[link.Item2].Value.TextValue),
                    owner =>
                        Assert.Equal(
                            Enumerable.Range(0, owner.Count()),
                            owner.Select(x => PositionOf(x)).Order()
                        )
                )
        );
    }

    [Fact]
    public void ProduceTableColumnLinksOncePerStoredTable()
    {
        IColumn a = new ModelColumn(new String("a"), new IntColumnType());
        IColumn b = new ModelColumn(new String("b"), new IntColumnType());
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection =
        [
            .. new SchemaProjection(
                new ModelSchema(
                    new String("s6"),
                    [
                        new ModelTable(new String("t"), [a, b], []),
                        new ModelTable(new String("t"), [b, a], []),
                    ],
                    []
                )
            ),
        ];

        _ = Assert.Single(Rows(projection, new TablesTable()));
        Assert.Equal(2, Rows(projection, new TablesToColumnsTable()).Count());
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        ISchema schema = new RelationalSchemaSchema();
        _ = Assert.Throws<NotSupportedException>(() =>
            new SchemaProjection(schema).Equals(new SchemaProjection(schema))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new SchemaProjection(new RelationalSchemaSchema()).Equals(new object())
        );
    }

    [Fact]
    public void SchemaEntityProjectionThrowsExceptionOnEquals()
    {
        ISchema schema = new RelationalSchemaSchema();
        _ = Assert.Throws<NotSupportedException>(() =>
            new SchemaEntityProjection(schema).Equals(new SchemaEntityProjection(schema))
        );
    }

    [Fact]
    public void RowsAndCellsThrowExceptionOnEqualsGetHashCodeAndToString()
    {
        IReadOnlyCollection<object> items =
        [
            .. new SchemaProjection(new RelationalSchemaSchema())
                .SelectMany(group => group)
                .SelectMany(row => new object[] { row }.Concat(row.Cells.Values)),
        ];

        Assert.All(
            items,
            item =>
            {
                _ = Assert.Throws<NotSupportedException>(() => item.Equals(item));
                _ = Assert.Throws<NotSupportedException>(() => item.GetHashCode());
                _ = Assert.Throws<NotSupportedException>(() => item.ToString());
            }
        );
        Assert.Contains(
            items,
            x => x.GetType().Name.StartsWith("CellSwitch", StringComparison.Ordinal)
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new SchemaProjection(new RelationalSchemaSchema()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new SchemaProjection(new RelationalSchemaSchema()).ToString()
        );
    }

    private static IEnumerable<string> TableIndexes(
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection
    )
    {
        return Rows(projection, new TablesToIndexesTable())
            .Select(x => x.Cells[new ReferenceToIndexColumn()].Value.TextValue)
            .Select(indexId =>
                OwnedColumns(
                    projection,
                    new IndexesToColumnsTable(),
                    new ReferenceToIndexColumn(),
                    indexId
                )
            );
    }

    private static IEnumerable<string> SchemaForeignKeys(
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection
    )
    {
        return Rows(projection, new SchemasToForeignKeysTable())
            .Select(x => x.Cells[new ReferenceToForeignKeyColumn()].Value.TextValue)
            .Select(foreignKeyId =>
            {
                IReadOnlyCollection<IRow> pairs =
                [
                    .. Rows(projection, new ForeignKeysToColumnsTable())
                        .Where(x =>
                            x.Cells[new ReferenceToForeignKeyColumn()].Value.TextValue
                            == foreignKeyId
                        )
                        .OrderBy(x => PositionOf(x)),
                ];

                return string.Join(
                    "->",
                    ColumnNames(projection, pairs, new ReferencingColumnColumn()),
                    ColumnNames(projection, pairs, new ReferencedColumnColumn())
                );
            });
    }

    private static string ColumnNames(
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection,
        IEnumerable<IRow> orderedRows,
        IColumn referenceToColumn
    )
    {
        return string.Join(
            ',',
            orderedRows
                .Select(x => x.Cells[referenceToColumn].Value.TextValue)
                .Select(columnId =>
                    Rows(projection, new ColumnsTable())
                        .Single(x =>
                            x.Cells[new UuidColumn()].Value.TextValue == columnId
                        )
                        .Cells[new NameColumn()]
                        .Value.TextValue
                )
        );
    }

    private static string OwnedColumns(
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection,
        ITable linkTable,
        IColumn referenceToOwner,
        string ownerId
    )
    {
        return ColumnNames(
            projection,
            Rows(projection, linkTable)
                .Where(x => x.Cells[referenceToOwner].Value.TextValue == ownerId)
                .OrderBy(PositionOf),
            new ReferenceToColumnColumn()
        );
    }

    private static int PositionOf(IRow row)
    {
        return int.Parse(
            row.Cells[new PositionColumn()].Value.TextValue,
            CultureInfo.InvariantCulture
        );
    }

    private static IEnumerable<IRow> Rows(
        IReadOnlyCollection<IGrouping<ITable, IRow>> projection,
        ITable table
    )
    {
        return projection.Single(x =>
            new TableHash(x.Key).SequenceEqual(new TableHash(table))
        );
    }
}
