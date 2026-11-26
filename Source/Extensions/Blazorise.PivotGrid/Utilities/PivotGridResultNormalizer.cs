#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
#endregion

namespace Blazorise.PivotGrid.Utilities;

internal static class PivotGridResultNormalizer
{
    public static PivotGridResult<TItem> Normalize<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( PivotGridResult<TItem> result )
    {
        if ( result is null )
            return null;

        var dataColumns = new List<PivotGridDataColumn<TItem>>();
        var dataColumnIndexes = new List<int>();
        var sourceDataColumns = result.DataColumns ?? [];

        for ( var dataColumnIndex = 0; dataColumnIndex < sourceDataColumns.Count; dataColumnIndex++ )
        {
            var dataColumn = sourceDataColumns[dataColumnIndex];

            if ( dataColumn?.Column is null || dataColumn.Aggregate is null )
                continue;

            dataColumns.Add( new( NormalizeAxisItem( dataColumn.Column ), dataColumn.Aggregate ) );
            dataColumnIndexes.Add( dataColumnIndex );
        }

        var rows = ( result.Rows ?? [] )
            .Where( row => row?.Row is not null )
            .Select( row =>
            {
                var rowAxisItem = NormalizeAxisItem( row.Row );

                return new PivotGridResultRow<TItem>(
                    rowAxisItem,
                    ProjectCells( row.Cells, dataColumns, dataColumnIndexes, rowAxisItem ) );
            } )
            .ToList();

        return new(
            result.RowFields?.Where( field => field is not null ).ToList() ?? [],
            result.ColumnFields?.Where( field => field is not null ).ToList() ?? [],
            result.Aggregates?.Where( aggregate => aggregate is not null ).ToList() ?? [],
            dataColumns,
            rows );
    }

    public static PivotGridResult<TItem> NormalizeVirtualized<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( PivotGridResult<TItem> result, PivotGridResult<TItem> currentResult )
    {
        var normalizedResult = Normalize( result );

        if ( normalizedResult is null || currentResult?.DataColumns is null || currentResult.DataColumns.Count == 0 )
            return normalizedResult ?? PivotGridResult<TItem>.Empty;

        var dataColumnIndexes = currentResult.DataColumns
            .Select( dataColumn => FindDataColumnIndex( normalizedResult.DataColumns, dataColumn ) )
            .ToList();

        var rows = normalizedResult.Rows
            .Select( row => new PivotGridResultRow<TItem>(
                row.Row,
                ProjectCells( row.Cells, currentResult.DataColumns, dataColumnIndexes, row.Row ) ) )
            .ToList();

        return new( currentResult.RowFields, currentResult.ColumnFields, currentResult.Aggregates, currentResult.DataColumns, rows );
    }

    private static int FindDataColumnIndex<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( IReadOnlyList<PivotGridDataColumn<TItem>> dataColumns, PivotGridDataColumn<TItem> currentDataColumn )
    {
        for ( var i = 0; i < dataColumns.Count; i++ )
        {
            var dataColumn = dataColumns[i];

            if ( PivotGridAxisItemEqualityComparer<TItem>.Instance.Equals( dataColumn.Column, currentDataColumn.Column )
                 && AggregateInfoMatches( dataColumn.Aggregate, currentDataColumn.Aggregate ) )
                return i;
        }

        return -1;
    }

    private static bool AggregateInfoMatches<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( PivotGridAggregateInfo<TItem> aggregate, PivotGridAggregateInfo<TItem> currentAggregate )
        => string.Equals( aggregate.Field, currentAggregate.Field, StringComparison.Ordinal )
            && string.Equals( aggregate.Caption, currentAggregate.Caption, StringComparison.Ordinal )
            && aggregate.Aggregate == currentAggregate.Aggregate;

    private static IReadOnlyList<PivotGridCell<TItem>> ProjectCells<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( IReadOnlyList<PivotGridCell<TItem>> sourceCells, IReadOnlyList<PivotGridDataColumn<TItem>> dataColumns, IReadOnlyList<int> sourceIndexes, PivotGridAxisItem<TItem> row )
        => sourceIndexes
            .Select( ( sourceIndex, index ) =>
                sourceCells is not null && sourceIndex >= 0 && sourceIndex < sourceCells.Count
                    ? CreateCell( sourceCells[sourceIndex], dataColumns[index], row )
                    : CreateEmptyCell( dataColumns[index], row ) )
            .ToList();

    private static PivotGridAxisItem<TItem> NormalizeAxisItem<TItem>( PivotGridAxisItem<TItem> axisItem )
        => axisItem.Values is not null && axisItem.Items is not null
            ? axisItem
            : new( axisItem.Values ?? [], axisItem.Items ?? [], axisItem.Level, axisItem.IsTotal, axisItem.IsGrandTotal );

    private static PivotGridCell<TItem> CreateCell<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( PivotGridCell<TItem> cell, PivotGridDataColumn<TItem> dataColumn, PivotGridAxisItem<TItem> row )
    {
        if ( cell is null )
            return CreateEmptyCell( dataColumn, row );

        var isColumnTotalsRow = row.IsTotal || row.IsGrandTotal;
        var isRowTotalsColumn = dataColumn.Column.IsTotal || dataColumn.Column.IsGrandTotal;

        return new( dataColumn, cell.Value, cell.FormattedValue ?? string.Empty, cell.Items ?? [], isRowTotalsColumn, isColumnTotalsRow, row.IsGrandTotal && dataColumn.Column.IsGrandTotal );
    }

    private static PivotGridCell<TItem> CreateEmptyCell<[DynamicallyAccessedMembers( MemberExpressionCompiler.FieldPathMembers )] TItem>( PivotGridDataColumn<TItem> dataColumn, PivotGridAxisItem<TItem> row )
    {
        var isColumnTotalsRow = row.IsTotal || row.IsGrandTotal;
        var isRowTotalsColumn = dataColumn.Column.IsTotal || dataColumn.Column.IsGrandTotal;

        return new( dataColumn, null, dataColumn.Aggregate.EmptyText, [], isRowTotalsColumn, isColumnTotalsRow, row.IsGrandTotal && dataColumn.Column.IsGrandTotal );
    }
}