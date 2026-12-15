namespace Loupedeck.KeypadGamesPlugin
{
    using System;

    /// <summary>Universal plugin: the games work whatever application is in the foreground.</summary>
    public class KeypadGamesApplication : ClientApplication
    {
        protected override String GetProcessName() => "";

        protected override String GetBundleName() => "";

        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
