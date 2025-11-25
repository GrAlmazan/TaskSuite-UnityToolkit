using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TaskItem
{
    public string title;
    public string description;
    public bool completed;
    public string category;
}

public class TaskSuiteData : ScriptableObject
{
    public List<TaskItem> tasks = new List<TaskItem>();

    public static TaskSuiteData LoadOrCreate()
    {
        string path = "Assets/TaskSuite/Editor/TaskSuiteData.asset";

        var data = UnityEditor.AssetDatabase.LoadAssetAtPath<TaskSuiteData>(path);
        if (data == null)
        {
            if (!UnityEditor.AssetDatabase.IsValidFolder("Assets/TaskSuite"))
                UnityEditor.AssetDatabase.CreateFolder("Assets", "TaskSuite");

            if (!UnityEditor.AssetDatabase.IsValidFolder("Assets/TaskSuite/Editor"))
                UnityEditor.AssetDatabase.CreateFolder("Assets/TaskSuite", "Editor");

            data = ScriptableObject.CreateInstance<TaskSuiteData>();
            UnityEditor.AssetDatabase.CreateAsset(data, path);
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }

        return data;
    }
}
