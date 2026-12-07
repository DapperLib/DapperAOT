using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Dapper.AOT.Test;

/// <summary>
/// The reader-level reads that generated code calls directly (the Npgsql arm), as opposed to
/// through <c>Command&lt;T&gt;</c>: same rows, same exceptions as Dapper.
/// </summary>
public class RowFactoryReadTests
{
    private static DataTableReader Reader(params int[] values)
    {
        var table = new DataTable();
        table.Columns.Add("x", typeof(int));
        foreach (var value in values) table.Rows.Add(value);
        return table.CreateDataReader();
    }

    private static readonly RowFactory<int> Factory = RowFactory.Inbuilt.Value<int>();

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 1 })]
    [InlineData(new[] { 1, 2, 3 })]
    public async Task ReadBuffered(int[] values)
    {
        Assert.Equal(values, Factory.ReadBuffered(Reader(values)));
        Assert.Equal(values, await Factory.ReadBufferedAsync(Reader(values)));
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 1 })]
    [InlineData(new[] { 1, 2, 3 })]
    public async Task ReadUnbuffered(int[] values)
    {
        Assert.Equal(values, Factory.ReadUnbuffered(Reader(values)));
        var list = new System.Collections.Generic.List<int>();
        await foreach (var value in Factory.ReadUnbufferedAsync(Reader(values))) list.Add(value);
        Assert.Equal(values, list);
    }

    [Fact]
    public void ReadUnbufferedIsLazy()
    {
        using var reader = Reader(1, 2, 3);
        using (var iter = Factory.ReadUnbuffered(reader).GetEnumerator())
        {
            Assert.True(iter.MoveNext());
            Assert.Equal(1, iter.Current);
        } // abandoned early: the rest is left unread
        Assert.True(reader.Read());
        Assert.Equal(2, reader.GetInt32(0));
    }

    [Fact]
    public async Task ReadBufferedManyColumns()
    {
        // past the stack-token limit, so the tokens are leased
        var table = new DataTable();
        for (int i = 0; i < 100; i++) table.Columns.Add("c" + i, typeof(int));
        table.Rows.Add(Enumerable.Range(0, 100).Cast<object>().ToArray());
        table.Rows.Add(Enumerable.Range(1, 100).Cast<object>().ToArray());
        Assert.Equal([0, 1], Factory.ReadBuffered(table.CreateDataReader()));
        Assert.Equal([0, 1], await Factory.ReadBufferedAsync(table.CreateDataReader()));
    }

    [Fact]
    public void SingleRowReads()
    {
        Assert.Equal(1, Factory.ReadFirst(Reader(1, 2)));
        Assert.Equal(1, Factory.ReadFirstOrDefault(Reader(1, 2)));
        Assert.Equal(0, Factory.ReadFirstOrDefault(Reader()));
        Assert.Equal(1, Factory.ReadSingle(Reader(1)));
        Assert.Equal(1, Factory.ReadSingleOrDefault(Reader(1)));
        Assert.Equal(0, Factory.ReadSingleOrDefault(Reader()));

        // the same exceptions LINQ (and so Dapper) throws
        var none = Assert.Throws<InvalidOperationException>(() => Factory.ReadFirst(Reader()));
        Assert.Equal(Assert.Throws<InvalidOperationException>(() => new int[0].First()).Message, none.Message);
        var many = Assert.Throws<InvalidOperationException>(() => Factory.ReadSingle(Reader(1, 2)));
        Assert.Equal(Assert.Throws<InvalidOperationException>(() => new[] { 1, 2 }.Single()).Message, many.Message);
        Assert.Throws<InvalidOperationException>(() => Factory.ReadSingle(Reader()));
        Assert.Throws<InvalidOperationException>(() => Factory.ReadSingleOrDefault(Reader(1, 2)));
    }

    [Fact]
    public void SingleRowReadsDrainTheResult()
    {
        using var reader = Reader(1, 2, 3);
        Assert.Equal(1, Factory.ReadFirst(reader));
        Assert.False(reader.Read()); // the rest of the rows were consumed
    }
}
