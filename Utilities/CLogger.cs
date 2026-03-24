using System.Text;
using UnityEngine;
public static class CLogger{
    [HideInCallstack]
	public static void Log(params object[] a){
#if !PRODUCTION
		StringBuilder sb = new StringBuilder(a[0].ToString());
		
		for(int i = 1, len = a.Length; i < len; ++i){
			sb.Append(" ");
			sb.Append(a[i].ToString());
		}
		Debug.Log(sb.ToString());
#endif
	}
    [HideInCallstack]
	public static void LogWarning(params object[] a){
#if !PRODUCTION
		StringBuilder sb = new StringBuilder(a[0].ToString());
		
		for(int i = 1, len = a.Length; i < len; ++i){
			sb.Append(" ");
			sb.Append(a[i].ToString());
		}
		Debug.LogWarning(sb.ToString());
#endif
	}
    [HideInCallstack]
	public static void LogError(params object[] a){
#if !PRODUCTION
		StringBuilder sb = new StringBuilder(a[0].ToString());
		
		for(int i = 1, len = a.Length; i < len; ++i){
			sb.Append(" ");
			sb.Append(a[i].ToString());
		}
		Debug.LogError(sb.ToString());
#endif	
	}
    [HideInCallstack]
	public static void LogTodo(params object[] a){
#if !PRODUCTION
		StringBuilder sb = new StringBuilder("TODO: ");
		
		for(int i = 0, len = a.Length; i < len; ++i){
			sb.Append(" ");
			sb.Append(a[i].ToString());
		}
		Debug.Log(sb.ToString());
#endif	
	}
}

// USE: CLogger.Log("Hello", I, a, "World");