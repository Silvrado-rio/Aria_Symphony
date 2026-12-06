using System;
using System.Reflection;
using UnityEditor;

public static class GameViewSize
{
    public static string Set(int requestedWidth=1600,int requestedHeight=900)
    {
        var assembly=typeof(Editor).Assembly;
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
        var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        object sizes=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static|BindingFlags.FlattenHierarchy).GetValue(null);
        var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");
        object group=sizesType.GetMethod("GetGroup").Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
        var groupClass=group.GetType();
        int count=(int)groupClass.GetMethod("GetTotalCount").Invoke(group,null);
        var sizeClass=assembly.GetType("UnityEditor.GameViewSize");
        int selected=-1;
        for(int i=0;i<count;i++)
        {
            object size=groupClass.GetMethod("GetGameViewSize").Invoke(group,new object[]{i});
            int width=(int)sizeClass.GetProperty("width").GetValue(size);
            int height=(int)sizeClass.GetProperty("height").GetValue(size);
            if(width==requestedWidth && height==requestedHeight) { selected=i; break; }
        }
        if(selected<0)
        {
            var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");
            object custom=Activator.CreateInstance(sizeClass,new[]{Enum.Parse(sizeType,"FixedResolution"),(object)requestedWidth,requestedHeight,"Aria Symphony "+requestedWidth+"x"+requestedHeight});
            groupClass.GetMethod("AddCustomSize").Invoke(group,new[]{custom});
            selected=count;
        }
        var gameViewType=assembly.GetType("UnityEditor.GameView");
        var window=EditorWindow.GetWindow(gameViewType);
        gameViewType.GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(window,selected);
        window.Repaint();
        return "Game View set to "+requestedWidth+"x"+requestedHeight+" for layout verification.";
    }
}
