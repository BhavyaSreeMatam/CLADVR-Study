using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SubTask))]
public class SubTaskEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        SubTask script = (SubTask)target;

        if (GUILayout.Button("Complete Sub Task", GUILayout.Height(40)))
        {
            script.CompleteSubtask();
        }
        if (GUILayout.Button("Fail Sub Task", GUILayout.Height(40)))
        {
            script.CheckIfTaskWasCompleted();
        }
        if (GUILayout.Button("Revert Sub Task", GUILayout.Height(40)))
        {
            script.RevertSubTask();
        }
    }
}
