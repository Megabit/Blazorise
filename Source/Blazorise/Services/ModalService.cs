#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Blazorise.Extensions;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise;

/// <summary>
/// Together with ModalProvider, handles the instantiation of modals with custom content.
/// </summary>
public class ModalService : IModalService
{
    #region Members

    private readonly Dictionary<string, ModalProvider> modalProviders = new( StringComparer.Ordinal );

    #endregion

    #region Methods

    /// <inheritdoc/>
    public ModalProvider ModalProvider { get; private set; }

    /// <inheritdoc/>
    public void SetModalProvider( ModalProvider modalProvider )
        => RegisterModalProvider( null, modalProvider );

    /// <inheritdoc/>
    public void RegisterModalProvider( string providerName, ModalProvider modalProvider )
    {
        if ( modalProvider is null )
            return;

        string resolvedProviderName = NormalizeProviderName( providerName );

        if ( resolvedProviderName.Length == 0 )
        {
            ModalProvider = modalProvider;
            modalProviders[resolvedProviderName] = modalProvider;

            return;
        }

        if ( modalProviders.TryGetValue( resolvedProviderName, out ModalProvider existingProvider )
            && !ReferenceEquals( existingProvider, modalProvider ) )
        {
            throw new InvalidOperationException( $"A ModalProvider named '{resolvedProviderName}' is already registered." );
        }

        modalProviders[resolvedProviderName] = modalProvider;
    }

    /// <inheritdoc/>
    public void UnregisterModalProvider( string providerName, ModalProvider modalProvider )
    {
        string resolvedProviderName = NormalizeProviderName( providerName );

        if ( !modalProviders.TryGetValue( resolvedProviderName, out ModalProvider existingProvider )
            || !ReferenceEquals( existingProvider, modalProvider ) )
        {
            return;
        }

        modalProviders.Remove( resolvedProviderName );

        if ( resolvedProviderName.Length == 0 )
        {
            ModalProvider = null;
        }
    }

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>() where TComponent : notnull, IComponent
        => Show( typeof( TComponent ) );

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title ) where TComponent : notnull, IComponent
        => Show( title, typeof( TComponent ) );

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title, ModalInstanceOptions modalProviderOptions ) where TComponent : notnull, IComponent
        => Show<TComponent>( title, null, modalProviderOptions );

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( Action<ModalProviderParameterBuilder<TComponent>> parameters ) where TComponent : notnull, IComponent
        => Show<TComponent>( string.Empty, parameters, null );

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( Action<ModalProviderParameterBuilder<TComponent>> parameters, ModalInstanceOptions modalInstanceOptions ) where TComponent : notnull, IComponent
        => Show<TComponent>( string.Empty, parameters, modalInstanceOptions );

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title, Action<ModalProviderParameterBuilder<TComponent>> parameters ) where TComponent : notnull, IComponent
        => Show<TComponent>( title, parameters, null );

    /// <inheritdoc/>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title, Action<ModalProviderParameterBuilder<TComponent>> parameters, ModalInstanceOptions modalInstanceOptions ) where TComponent : notnull, IComponent
    {
        RenderFragment childContent = BuildParameterfulContent<TComponent>( parameters );
        return Show( title, childContent, modalInstanceOptions );
    }

    /// <inheritdoc/>
    public Task<ModalInstance> Show( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType )
        => Show( string.Empty, componentType );

    /// <inheritdoc/>
    public Task<ModalInstance> Show( string title, [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType )
        => Show( title, componentType, null, null );

    /// <inheritdoc/>
    public Task<ModalInstance> Show( RenderFragment content )
        => Show( string.Empty, content );

    /// <inheritdoc/>
    public Task<ModalInstance> Show( string title, RenderFragment content )
        => Show( title, content, null );

    /// <inheritdoc/>
    public Task<ModalInstance> Show( string title, [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType, Dictionary<string, object> componentParameters = null, ModalInstanceOptions modalInstanceOptions = null )
    {
        RenderFragment childContent = BuildParameterfulContent( componentType, componentParameters );
        return Show( title, childContent, modalInstanceOptions );
    }

    /// <inheritdoc/>
    public Task<ModalInstance> Show( string title, RenderFragment childContent, ModalInstanceOptions modalInstanceOptions = null )
    {
        return ResolveModalProvider( modalInstanceOptions?.ProviderName ).Show( title, childContent, modalInstanceOptions );
    }

    /// <inheritdoc/>
    public Task Show( ModalInstance modalInstance )
        => modalInstance?.ModalProvider?.Show( modalInstance ) ?? Task.CompletedTask;

    /// <inheritdoc/>
    public Task Hide()
        => Hide( (string)null );

    /// <inheritdoc/>
    public Task Hide( string providerName )
        => ResolveModalProvider( providerName ).Hide();

    /// <inheritdoc/>
    public Task Hide( ModalInstance modalInstance )
        => modalInstance?.ModalProvider?.Hide( modalInstance ) ?? Task.CompletedTask;

    /// <inheritdoc/>
    public IEnumerable<ModalInstance> GetInstances()
        => ResolveModalProvider( null ).GetInstances();

    /// <inheritdoc/>
    public Task Reset()
        => ResolveModalProvider( null ).Reset();

    /// <inheritdoc/>
    public Task Remove( ModalInstance modalInstance )
        => modalInstance?.ModalProvider?.Remove( modalInstance ) ?? Task.CompletedTask;

    private ModalProvider ResolveModalProvider( string providerName )
    {
        string resolvedProviderName = NormalizeProviderName( providerName );

        if ( modalProviders.TryGetValue( resolvedProviderName, out ModalProvider modalProvider ) )
            return modalProvider;

        if ( resolvedProviderName.Length == 0 )
            throw new InvalidOperationException( "A default ModalProvider is not registered. Add a ModalProvider component to the application layout." );

        throw new InvalidOperationException( $"A ModalProvider named '{resolvedProviderName}' is not registered." );
    }

    private static string NormalizeProviderName( string providerName )
    {
        return string.IsNullOrWhiteSpace( providerName )
            ? string.Empty
            : providerName.Trim();
    }

    private static RenderFragment BuildParameterfulContent( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType, Dictionary<string, object> componentParameters )
    {
        return new RenderFragment( __builder =>
        {
            __builder.OpenComponent( componentType );

            if ( componentParameters is not null )
            {
                __builder.Attributes( componentParameters, 1 );
            }

            __builder.CloseComponent();
        } );
    }

    private static RenderFragment BuildParameterfulContent<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( Action<ModalProviderParameterBuilder<TComponent>> parameters ) where TComponent : notnull, IComponent
    {
        return new RenderFragment( __builder =>
        {
            __builder.OpenComponent<TComponent>();

            if ( parameters is not null )
            {
                ModalProviderParameterBuilder<TComponent> parameterBuilder = new();
                parameters( parameterBuilder );

                if ( parameterBuilder.Parameters is not null )
                {
                    __builder.Attributes( parameterBuilder.Parameters, 1 );
                }
            }

            __builder.CloseComponent();
        } );
    }

    #endregion
}