using System;

namespace ColorEmojiTest;

public partial class App : System.Windows.Application
{
    static App()
    {
        // The COLRv1 paint-tree walker has an opt-in diagnostic log at %TEMP%\wpfaot-colorv1.log
        // (controlled by env var WPFAOT_COLORV1_DEBUG). It used to be force-enabled here during
        // bring-up; that was making rendering visibly janky on Win11 (per-paint-element string
        // formatting + file I/O per frame). Set the env var manually before launch when you
        // actually need a paint-tree trace, otherwise leave logging off for performance work.
    }
}
