using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(AnimationSequencer))]
public class AnimationSequencerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        AnimationSequencer script = (AnimationSequencer)target;

        if (GUILayout.Button("Run Animation Sequencer", GUILayout.Height(40)))
        {
            script.PlaySequence();
        }
    }
}
