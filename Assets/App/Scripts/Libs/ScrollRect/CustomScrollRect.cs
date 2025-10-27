using App.Scripts.SceneCubics.Features.CubeDrag.Data;
using R3;
using UnityEngine.EventSystems;

namespace App.Scripts.Libs.ScrollRect
{
    public class CustomScrollRect : UnityEngine.UI.ScrollRect
    {
        private bool _isDragging;
        
        public ScrollDragData ScrollData { get; set; } = new ScrollDragData();

        private readonly Subject<DragEvent> _onDrag = new();
        public Observable<DragEvent> OnDragging => _onDrag;
        
        
        public void SetScrollDragActive(bool isActive) => _isDragging = isActive;

        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            base.OnInitializePotentialDrag(eventData);
            eventData.useDragThreshold = false;
        }

        public override void OnBeginDrag(PointerEventData eventData)
        {
            base.OnBeginDrag(eventData);
            _onDrag.OnNext(new DragEvent(eventData.pressPosition, DragEventType.Begin));
        }
        
        public override void OnDrag(PointerEventData eventData)
        {
            if(_isDragging) 
                base.OnDrag(eventData);
            
            _onDrag.OnNext(new DragEvent(eventData.position, DragEventType.Drag));
        }
        
        public override void OnEndDrag(PointerEventData eventData)
        {
            base.OnEndDrag(eventData);
            _onDrag.OnNext(new DragEvent(eventData.position, DragEventType.End));
        }
    }
}
