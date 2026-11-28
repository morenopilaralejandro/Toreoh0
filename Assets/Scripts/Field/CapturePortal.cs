public class CapturePortal 
{
    public CapturePortalComponentAttributes CapturePortalComponentAttributes;
    public CapturePortalComponentAppearance CapturePortalComponentAppearance;
    public CapturePortalComponentSfx CapturePortalComponentSfx;

    public CapturePortal(CapturePortalData data)
    {
        CapturePortalComponentAttributes = new CapturePortalComponentAttributes(data);
        CapturePortalComponentAppearance = new CapturePortalComponentAppearance(data);
        CapturePortalComponentSfx = new CapturePortalComponentSfx(data);
    }
}
