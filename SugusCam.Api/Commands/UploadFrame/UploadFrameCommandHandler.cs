using Microsoft.AspNetCore.Authentication;
using SugusCam.Api.Storage;

namespace SugusCam.Api.Commands.UploadFrame
{
    public class UploadFrameCommandHandler
    {
        public void Handle(UploadFrameCommand command)
        {
            FrameStore.SaveFrame(command.Frame);
        }
    }
}
