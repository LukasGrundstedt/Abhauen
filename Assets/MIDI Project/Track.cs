using System.Collections.Generic;
using UnityEngine;

namespace Assets.MIDI_Project
{
    public struct Note
    {
        
    }

    public struct Bar
    {
        public Dictionary<float, List<Note>> Notes;
    }

    public struct Track
    {
        public int Tempo;
        public Beat Beat;
    }

    public enum Beat
    {
        TwoQuarter,
        ThreeQuarter,
        FourQuarter
    }

    public enum Tone
    {
        c,
        d,
        e,
        f,
        g,
        a,
        h
    }
}
