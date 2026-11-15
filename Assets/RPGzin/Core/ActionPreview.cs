namespace RPGzin.Core
{
    // Estado local de intenção: nunca modifica a simulação nem envia comandos.
    public sealed class ActionPreview
    {
        string action; int actor, x, y, target, revision;
        public bool Pending => action != null;
        public string Action => action;
        public int X => x;
        public int Y => y;
        public void Cancel() { action=null; }
        public void Invalidate(int currentRevision) { if(Pending && revision!=currentRevision) Cancel(); }
        public bool Confirm(string nextAction,int nextActor,int nextX,int nextY,int nextTarget,int currentRevision)
        {
            if(Pending && action==nextAction && actor==nextActor && x==nextX && y==nextY && target==nextTarget && revision==currentRevision)
            { Cancel(); return true; }
            action=nextAction; actor=nextActor; x=nextX; y=nextY; target=nextTarget; revision=currentRevision; return false;
        }
    }
}
