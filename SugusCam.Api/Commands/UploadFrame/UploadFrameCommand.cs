namespace SugusCam.Api.Commands.UploadFrame
{
    public class UploadFrameCommand
    {
        public byte[] Frame { get; }

        public UploadFrameCommand(byte[] frame)
        {
            Frame = frame;
        }
    }
}
