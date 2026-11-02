namespace Blazorise.Bootstrap6.Providers;

public sealed class Bootstrap6EnumerationNameBuilder<T> : IEnumerationNameBuilder<T>
    where T : Enumeration<T>
{
    #region Members

    private readonly EnumerationNameBuilder<T> nameBuilder = new();

    #endregion

    #region Methods

    public string BuildName( Enumeration<T> enumeration )
    {
        var name = nameBuilder.BuildName( enumeration );

        if ( enumeration.ParentEnumeration is not { } parent )
        {
            return name;
        }

        var parentName = nameBuilder.BuildName( parent );

        if ( string.IsNullOrWhiteSpace( parentName ) )
        {
            return name;
        }

        return $"{BuildName( parent )}-{name[( parentName.Length + 1 )..]}";
    }

    #endregion
}