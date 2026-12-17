using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace Harbor
{
    // Only the local player reads devices. World rules never poll a keyboard.
    public struct WalkInput
    {
        public Vector2 move, orbit;
        public bool run, interact, cycle, pause, save, reset, map;
        public float zoom;
        public static WalkInput Read()
        {
            var state = new WalkInput();
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if(k != null)
            {
                state.move = new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),
                                         (k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                state.run=k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
                state.interact=k.eKey.wasPressedThisFrame;
                state.cycle=k.tabKey.wasPressedThisFrame;
                state.pause=k.escapeKey.wasPressedThisFrame;
                state.save=k.f5Key.wasPressedThisFrame;
                state.map=k.mKey.wasPressedThisFrame;
                state.reset=k.rKey.wasPressedThisFrame;
            }
            var mouse=Mouse.current;
            if(mouse != null)
            {
                if(mouse.rightButton.isPressed) state.orbit=mouse.delta.ReadValue();
                state.zoom=Mathf.Sign(mouse.scroll.ReadValue().y);
                if(mouse.scroll.ReadValue().y==0) state.zoom=0;
            }
#else
            state.move = new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),
                                     (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            state.run=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
            state.interact=Input.GetKeyDown(KeyCode.E);
            state.cycle=Input.GetKeyDown(KeyCode.Tab);
            state.pause=Input.GetKeyDown(KeyCode.Escape);
            state.save=Input.GetKeyDown(KeyCode.F5);
            state.map=Input.GetKeyDown(KeyCode.M);
            state.reset=Input.GetKeyDown(KeyCode.R);
            if(Input.GetMouseButton(1)) state.orbit=new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"))*10;
            state.zoom=Input.mouseScrollDelta.y;
#endif
            return state;
        }
    }
    public sealed class WalkCamera
    {
        
        readonly Transform player;
        public readonly Camera Lens;
        float yaw=62, pitch=23, zoom, angle=23, range=5.6f;
        int mode;
        public string Mode => mode==0?"跟随":mode==1?"斜俯视":"俯视";

        public WalkCamera(Transform actor, Camera camera)
        {
            player=actor;
            Lens=camera;
            Lens.clearFlags=CameraClearFlags.SolidColor;
            Lens.backgroundColor=new Color(.64f,.85f,.96f);
            Lens.nearClipPlane=.055f;
            Lens.fieldOfView=52;
            player.gameObject.layer=2;
            SetView();
        }

        public Intent Step(WalkInput state)
        {
            if(state.cycle) mode=(mode+1)%3;
            if(state.reset){ mode=0; yaw=62; pitch=23; zoom=0; }
            yaw+=state.orbit.x*.19f;
            if(mode==0) pitch=Mathf.Clamp(pitch-state.orbit.y*.18f,9,40);
            zoom=Mathf.Clamp(zoom-state.zoom*.8f,-2.5f,6);
            float blend=1-Mathf.Exp(-9*Time.deltaTime);
            angle=Mathf.Lerp(angle,mode==0?pitch:mode==1?51:89,blend);
            range=Mathf.Lerp(range,(mode==0?5.6f:mode==1?11:17)+zoom,blend);
            var direction=Quaternion.Euler(0,yaw,0)*new Vector3(state.move.x,0,state.move.y).normalized;
            return new Intent{dx=direction.x,dz=direction.z,run=state.run};
        }
        public void Face(float heading){yaw=heading;}
        public void Follow(){SetView();}
        void SetView()
        {
            var focus=player.position+Vector3.up*1.14f;
            var rotation=Quaternion.Euler(angle,yaw,0);
            var back=rotation*Vector3.back;
            float d=range;
            if(Physics.SphereCast(focus,.17f,back,out var hit,d,~(1<<2)))
                d=Mathf.Max(.45f,hit.distance-.1f);
            Lens.transform.SetPositionAndRotation(focus+back*d,rotation);
        }
    }
}
