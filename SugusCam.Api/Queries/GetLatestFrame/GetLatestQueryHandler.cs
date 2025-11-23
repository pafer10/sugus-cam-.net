namespace SugusCam.Api.Queries.GetLatestFrame
{
    public class GetLatestQueryHandler
    {
        public byte[]? Handle(GetLatestFrameQuery query)
        {
            return Storage.FrameStore.LatestFrame;
        }
    }
}
