namespace FirstCheque
{
    public sealed partial class PlacementRun
    {
        public struct SignedBox
        {
            public int box, content, examiners, spare;
            public bool exists;
            public Bay lastBay;
        }
        public SignedBox BoxAtClose(Job job,int box)
        {
            if(!Finished || (int)job<0 || (int)job>1 || box<0 || box>1)return default(SignedBox);
            var load=trucks[(int)job];
            if(load==null)return default(SignedBox);
            return new SignedBox{exists=true,box=box,content=load.contents[box],lastBay=load.bays[box],
                examiners=load.examiners[box],spare=load.spare};
        }
    }
}
