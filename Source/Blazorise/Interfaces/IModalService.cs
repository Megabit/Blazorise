#region Using directives
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
#endregion

namespace Blazorise;

/// <summary>
/// Together with ModalProvider, handles the instantiation of modals with custom content.
/// </summary>
public interface IModalService
{
    /// <summary>
    /// Required Modal Provider that manages the instantiation of modals with custom content.
    /// </summary>
    public ModalProvider ModalProvider { get; }

    /// <summary>
    /// Sets the required Modal Provider.
    /// </summary>
    /// <param name="modalProvider"></param>
    public void SetModalProvider( ModalProvider modalProvider );

    /// <summary>
    /// Registers a Modal Provider.
    /// </summary>
    /// <param name="providerName">The provider name. A null or empty value registers the default provider.</param>
    /// <param name="modalProvider">The Modal Provider.</param>
    public void RegisterModalProvider( string providerName, ModalProvider modalProvider );

    /// <summary>
    /// Unregisters a Modal Provider.
    /// </summary>
    /// <param name="providerName">The provider name. A null or empty value unregisters the default provider.</param>
    /// <param name="modalProvider">The Modal Provider.</param>
    public void UnregisterModalProvider( string providerName, ModalProvider modalProvider );

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>() where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    /// <param name="title"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title ) where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( Action<ModalProviderParameterBuilder<TComponent>> parameters ) where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    /// <param name="parameters"></param>
    /// <param name="modalInstanceOptions"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( Action<ModalProviderParameterBuilder<TComponent>> parameters, ModalInstanceOptions modalInstanceOptions ) where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    /// <param name="title"></param>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title, Action<ModalProviderParameterBuilder<TComponent>> parameters ) where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    /// <param name="title"></param>
    /// <param name="modalInstanceOptions"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title, ModalInstanceOptions modalInstanceOptions ) where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is TComponent.
    /// </summary>
    /// <typeparam name="TComponent"></typeparam>
    /// <param name="title"></param>
    /// <param name="parameters"></param>
    /// <param name="modalInstanceOptions"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show<[DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] TComponent>( string title, Action<ModalProviderParameterBuilder<TComponent>> parameters, ModalInstanceOptions modalInstanceOptions ) where TComponent : notnull, IComponent;

    /// <summary>
    /// Shows a Modal where the content is of componentType.
    /// </summary>
    /// <param name="componentType"></param>
    public Task<ModalInstance> Show( [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType );

    /// <summary>
    /// Shows a Modal where the content is of componentType.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="componentType"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show( string title, [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType );

    /// <summary>
    /// Shows a Modal where the content is a RenderFragment.
    /// </summary>
    /// <param name="content"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show( RenderFragment content )
        => Show( string.Empty, content );

    /// <summary>
    /// Shows a Modal where the content is a RenderFragment.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="content"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show( string title, RenderFragment content )
        => Show( title, content, null );

    /// <summary>
    /// Shows a Modal where the content is of componentType.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="componentType"></param>
    /// <param name="componentParameters"></param>
    /// <param name="modalInstanceOptions"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show( string title, [DynamicallyAccessedMembers( DynamicallyAccessedMemberTypes.All )] Type componentType, Dictionary<string, object> componentParameters = null, ModalInstanceOptions modalInstanceOptions = null );

    /// <summary>
    /// Shows a Modal where the content is a RenderFragment.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="childContent"></param>
    /// <param name="modalInstanceOptions"></param>
    /// <returns></returns>
    public Task<ModalInstance> Show( string title, RenderFragment childContent, ModalInstanceOptions modalInstanceOptions = null );

    /// <summary>
    /// Shows the modal from a given modal instance.
    /// </summary>
    /// <returns></returns>
    public Task Show( ModalInstance modalInstance );

    /// <summary>
    /// Hides currently opened modal.
    /// </summary>
    /// <returns></returns>
    public Task Hide();

    /// <summary>
    /// Hides currently opened modal from the specified Modal Provider.
    /// </summary>
    /// <param name="providerName">The provider name. A null or empty value hides from the default provider.</param>
    /// <returns></returns>
    public Task Hide( string providerName );

    /// <summary>
    /// Hides the modal.
    /// </summary>
    /// <returns></returns>
    public Task Hide( ModalInstance modalInstance );

    /// <summary>
    /// Returns all the modal instances.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<ModalInstance> GetInstances();

    /// <summary>
    /// Explicitly removes the modal instance from the ModalProvider.
    /// </summary>
    /// <returns></returns>
    public Task Remove( ModalInstance modalInstance );

    /// <summary>
    /// Resets the state of the ModalProvider.
    /// Any existing instances will be cleared.
    /// </summary>
    /// <returns></returns>
    public Task Reset();

}