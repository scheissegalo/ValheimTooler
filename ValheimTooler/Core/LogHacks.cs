using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using ValheimTooler.Utils;

namespace ValheimTooler.Core
{
    public static class LogHacks
    {
        public static bool s_showLog = false;

        private const int MaxEntries = 200;
        private static readonly List<Entry> s_entries = new List<Entry>();
        private static readonly StringBuilder s_builder = new StringBuilder();
        private static Vector2 s_scroll = Vector2.zero;
        private static Rect s_window = new Rect(30f, 30f, 700f, 420f);
        private static bool s_subscribed = false;

        private struct Entry
        {
            public string Text;
            public LogType Type;
        }

        public static void Start()
        {
            if (s_subscribed)
            {
                return;
            }

            Application.logMessageReceived += OnLogMessage;
            s_subscribed = true;
        }

        private static void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            if (string.IsNullOrEmpty(condition))
            {
                return;
            }

            if (s_entries.Count >= MaxEntries)
            {
                s_entries.RemoveAt(0);
            }

            s_entries.Add(new Entry { Text = condition, Type = type });
        }

        public static void DrawWindow()
        {
            if (!s_showLog)
            {
                return;
            }

            s_window = GUILayout.Window(1002, s_window, DisplayWindow, VTLocalization.instance.Localize("$vt_log_title"), GUILayout.Width(700f), GUILayout.Height(420f));
        }

        private static void DisplayWindow(int windowID)
        {
            GUILayout.BeginVertical();

            GUILayout.BeginHorizontal();
            {
                if (GUILayout.Button(VTLocalization.instance.Localize("$vt_log_copy")))
                {
                    GUIUtility.systemCopyBuffer = BuildText();
                }
                if (GUILayout.Button(VTLocalization.instance.Localize("$vt_log_clear")))
                {
                    s_entries.Clear();
                }
                if (GUILayout.Button(VTLocalization.instance.Localize("$vt_log_close")))
                {
                    s_showLog = false;
                }
            }
            GUILayout.EndHorizontal();

            s_scroll = GUILayout.BeginScrollView(s_scroll, GUILayout.ExpandHeight(true));
            {
                if (s_entries.Count == 0)
                {
                    GUILayout.Label(VTLocalization.instance.Localize("$vt_log_empty"));
                }
                else
                {
                    for (int i = s_entries.Count - 1; i >= 0; i--)
                    {
                        Entry entry = s_entries[i];
                        GUIStyle style = new GUIStyle(GUI.skin.label);
                        style.wordWrap = true;
                        style.normal.textColor = GetColor(entry.Type);
                        GUILayout.Label(entry.Text, style);
                    }
                }
            }
            GUILayout.EndScrollView();

            GUILayout.EndVertical();
            GUI.DragWindow();
        }

        private static string BuildText()
        {
            s_builder.Length = 0;
            foreach (Entry entry in s_entries)
            {
                s_builder.AppendLine(entry.Text);
            }
            return s_builder.ToString();
        }

        private static Color GetColor(LogType type)
        {
            switch (type)
            {
                case LogType.Error:
                case LogType.Exception:
                    return new Color(1f, 0.4f, 0.4f);
                case LogType.Warning:
                    return new Color(1f, 0.85f, 0.4f);
                case LogType.Assert:
                    return new Color(0.6f, 0.8f, 1f);
                default:
                    return Color.white;
            }
        }
    }
}
