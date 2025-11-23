namespace SugusCam.Api.Storage
{
    public class FrameStore
    {
        public static byte[]? LatestFrame { get; private set; } //guarda última foto

        public static void SaveFrame(byte[] frame)
        {
            LatestFrame = frame;
        }
    }
}
