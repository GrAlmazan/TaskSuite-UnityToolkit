using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class TaskSuiteWindow : EditorWindow
{
    private enum Tab { Tasks, Completed, Settings }
    private Tab currentTab = Tab.Tasks;

    private TaskSuiteData data;
    private Vector2 scroll;

    private Dictionary<TaskItem, bool> expandState = new Dictionary<TaskItem, bool>();

    // Predefined categories
    private readonly List<string> predefinedCategories = new List<string>
    {
        "Game Design",
        "Programming",
        "Art",
        "Audio",
        "UI/UX",
        "Bugs",
        "Other"
    };

    // Colors for completed tasks by category
    private readonly Dictionary<string, Color> categoryColors = new Dictionary<string, Color>
    {
        {"Game Design", new Color(0.20f, 0.60f, 0.35f)},
        {"Programming", new Color(0.15f, 0.35f, 0.65f)},
        {"Art",        new Color(0.90f, 0.75f, 0.18f)},
        {"Audio",      new Color(0.75f, 0.30f, 0.30f)},
        {"UI/UX",      new Color(0.60f, 0.45f, 0.40f)},
        {"Bugs",       new Color(0.85f, 0.40f, 0.30f)},
        {"Other",      new Color(0.80f, 0.80f, 0.80f)}
    };

    [MenuItem("Tools/TaskSuite Manager")]
    public static void ShowWindow()
    {
        var window = GetWindow<TaskSuiteWindow>("TaskSuite");
        window.minSize = new Vector2(550, 420);
    }

    private void OnEnable()
    {
        data = TaskSuiteData.LoadOrCreate();
    }

    private void OnGUI()
    {
        DrawTabs();

        GUILayout.Space(10);

        switch (currentTab)
        {
            case Tab.Tasks: DrawTasksView(); break;
            case Tab.Completed: DrawCompletedView(); break;
            case Tab.Settings: DrawSettingsView(); break;
        }

        if (GUI.changed)
            EditorUtility.SetDirty(data);
    }

    private void DrawTabs()
    {
        GUILayout.BeginHorizontal(EditorStyles.toolbar);

        if (GUILayout.Toggle(currentTab == Tab.Tasks, "Tasks", EditorStyles.toolbarButton))
            currentTab = Tab.Tasks;

        if (GUILayout.Toggle(currentTab == Tab.Completed, "Completed", EditorStyles.toolbarButton))
            currentTab = Tab.Completed;

        if (GUILayout.Toggle(currentTab == Tab.Settings, "Settings", EditorStyles.toolbarButton))
            currentTab = Tab.Settings;

        GUILayout.EndHorizontal();
    }

    // ────────────────────────────────────────────────
    // TASKS VIEW
    // ────────────────────────────────────────────────
    private void DrawTasksView()
    {
        scroll = GUILayout.BeginScrollView(scroll);

        List<TaskItem> delayedComplete = new List<TaskItem>();
        List<TaskItem> delayedDelete = new List<TaskItem>();

        foreach (var task in data.tasks)
        {
            if (task.completed) continue;

            if (!expandState.ContainsKey(task))
                expandState[task] = false;

            // Color when completed (not used here, but consistent)
            Color originalColor = GUI.backgroundColor;

            GUILayout.BeginVertical("box");

            GUILayout.BeginHorizontal();

            // Checkbox
            bool newState = GUILayout.Toggle(task.completed, "", GUILayout.Width(20));
            if (newState != task.completed)
                delayedComplete.Add(task);

            // Category popup
            int index = predefinedCategories.IndexOf(task.category);
            if (index < 0) index = 0;
            index = EditorGUILayout.Popup(index, predefinedCategories.ToArray(), GUILayout.Width(120));
            task.category = predefinedCategories[index];

            // Title
            task.title = GUILayout.TextField(task.title);

            // Expand button
            if (GUILayout.Button(expandState[task] ? "▼" : "▶", GUILayout.Width(25)))
                expandState[task] = !expandState[task];

            GUILayout.EndHorizontal();

            // Expanded content
            if (expandState[task])
            {
                GUILayout.Space(5);
                GUILayout.Label("Description:");
                task.description = GUILayout.TextArea(task.description, GUILayout.Height(60));

                GUILayout.Space(8);

                if (GUILayout.Button("Delete Task"))
                    delayedDelete.Add(task);
            }

            GUILayout.EndVertical();
            GUILayout.Space(8);

            GUI.backgroundColor = originalColor;
        }

        foreach (var del in delayedDelete)
            data.tasks.Remove(del);

        foreach (var done in delayedComplete)
            done.completed = true;

        GUILayout.EndScrollView();

        GUILayout.Space(10);

        if (GUILayout.Button("Add Task", GUILayout.Height(30)))
        {
            var newTask = new TaskItem()
            {
                title = "New Task",
                description = "",
                category = "Other",
                completed = false
            };

            data.tasks.Add(newTask);
            expandState[newTask] = true;

            EditorUtility.SetDirty(data);
        }
    }

    // ────────────────────────────────────────────────
    // COMPLETED VIEW
    // ────────────────────────────────────────────────
    private void DrawCompletedView()
    {
        scroll = GUILayout.BeginScrollView(scroll);

        List<TaskItem> delayedRestore = new List<TaskItem>();
        List<TaskItem> delayedDelete = new List<TaskItem>();

        foreach (var task in data.tasks)
        {
            if (!task.completed) continue;

            if (!expandState.ContainsKey(task))
                expandState[task] = false;

            // Color card based on category
            Color originalColor = GUI.backgroundColor;
            if (categoryColors.ContainsKey(task.category))
                GUI.backgroundColor = categoryColors[task.category];

            GUILayout.BeginVertical("box");
            GUI.backgroundColor = originalColor;

            GUILayout.BeginHorizontal();

            bool newState = GUILayout.Toggle(task.completed, "", GUILayout.Width(20));
            if (!newState)
                delayedRestore.Add(task);

            int index = predefinedCategories.IndexOf(task.category);
            if (index < 0) index = 0;
            index = EditorGUILayout.Popup(index, predefinedCategories.ToArray(), GUILayout.Width(120));
            task.category = predefinedCategories[index];

            task.title = GUILayout.TextField(task.title);

            if (GUILayout.Button(expandState[task] ? "▼" : "▶", GUILayout.Width(25)))
                expandState[task] = !expandState[task];

            GUILayout.EndHorizontal();

            if (expandState[task])
            {
                GUILayout.Space(5);
                GUILayout.Label("Description:");
                task.description = GUILayout.TextArea(task.description, GUILayout.Height(60));

                GUILayout.Space(8);

                if (GUILayout.Button("Delete Task"))
                    delayedDelete.Add(task);
            }

            GUILayout.EndVertical();
            GUILayout.Space(8);
        }

        foreach (var restore in delayedRestore)
            restore.completed = false;

        foreach (var del in delayedDelete)
            data.tasks.Remove(del);

        GUILayout.EndScrollView();
    }

    private void DrawSettingsView()
    {
        GUILayout.Label("Settings Menu (we will edit this later)");
    }
}
