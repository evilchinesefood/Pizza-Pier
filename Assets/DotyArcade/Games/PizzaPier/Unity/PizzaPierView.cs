using System;
using DotyArcade.Runtime;
using DotyArcade.Sdk;
using UnityEngine;

namespace DotyArcade.Games.PizzaPier
{
    public sealed class PizzaPierView : IGameView, IGameHudView, IGameSoundtrack
    {
        PizzaPierGame game;
        PierStage stage;
        PierHud hud;
        PierMusic music;
        AudioClip pending;
        public AudioClip Score => music?.Score;
        public AudioClip TakeEffect()
        {
            var cue = pending;
            pending = null;
            return cue;
        }
        public void Mount(IGameModule module, Transform root)
        {
            game = (PizzaPierGame)module;
            stage = new PierStage(root,game);
            stage.Build();
            hud = new PierHud(root,stage,game);
            music = new PierMusic();
            game.Changed += React;
            Render(0);
        }
        void React(PierEvent e)
        {
            stage.React(e);
            hud.React(e);
            string cue = e.Kind switch {
                ActionKind.Serve => "serve", ActionKind.Combo => "combo",
                ActionKind.Buy => "build", ActionKind.Boost => "boost", ActionKind.Dash => "dash",
                ActionKind.Pass => "collect", ActionKind.Take => "collect", ActionKind.Win => "win", ActionKind.Pour => "bake",
                ActionKind.Miss => "miss", _ => null
            };
            if (cue != null) pending = music.Effect(cue);
        }
        public void Render(float seconds)
        {
            if (game == null || game.Paused) return;
            stage.Render(seconds);
            hud.Paint(seconds);
        }
        public void Dispose()
        {
            if (game != null) game.Changed -= React;
            hud?.Dispose(); stage?.Dispose(); music?.Dispose();
            hud = null; stage = null; pending = null; music = null; game = null;
        }
    }
}
