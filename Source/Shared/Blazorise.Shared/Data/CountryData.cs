#region Using directives
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Blazorise.Shared.Models;
#endregion

namespace Blazorise.Shared.Data;

public class CountryData
{
    private static readonly Lazy<List<Country>> countries = new( LoadData );

    public Task<IEnumerable<Country>> GetDataAsync()
        => Task.FromResult<IEnumerable<Country>>( countries.Value );

    private static List<Country> LoadData()
    {
        var assembly = typeof( CountryData ).Assembly;
        using var stream = assembly.GetManifestResourceStream( "Blazorise.Shared.Resources.CountryData.json" );
        return JsonSerializer.Deserialize( stream, SharedDataJsonContext.Default.ListCountry );
    }
}