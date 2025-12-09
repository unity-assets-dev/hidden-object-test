using UnityEngine;

public class SceneContextInstaller : EntryUIKitInstaller {
    
    protected override void BindServices() {
        var maps = LoadMaps();
        
        Container.BindAsSingleFromInstance(maps);
        
        Container.BindAsSingleFromInstanceMono<Effects>();
        Container.BindAsSingleFromInstanceMono<ObjectMapping>();
        
        OnType<IApplicationService>()
            .EachNonAlloc(type => Container.BindInterfacesAndSelfTo(type).AsSingle());
    }

    private ObjectMap[] LoadMaps() {
        return Resources.LoadAll<ObjectMap>("Layouts");
    }

    protected override void OnBindTargetInstances() {
        
    }

}