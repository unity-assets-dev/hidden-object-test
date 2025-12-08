public class SceneContextInstaller : EntryUIKitInstaller {
    
    
    protected override void BindServices() {
        OnType<IApplicationService>()
            .EachNonAlloc(type => Container.BindInterfacesAndSelfTo(type).AsSingle());
    }

    protected override void OnBindTargetInstances() {
        
    }

}