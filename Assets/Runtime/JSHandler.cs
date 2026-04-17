/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  JSHandler.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  04/17/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System;
using UnityEngine;

namespace MGS.JSLib
{
    public sealed class JSHandler : MonoBehaviour
    {
        #region Unity call JS
        public void CallJS(string parameter)
        {
            JSLib.CallFunc("CallJS", parameter);
        }

        public void CallJS(string funcName, string parameter)
        {
            JSLib.CallFunc(funcName, parameter);
        }

        public string CallJSBack(string parameter)
        {
            return JSLib.CallFuncBack("CallJSBack", parameter);
        }

        public string CallJSBack(string funcName, string parameter)
        {
            return JSLib.CallFuncBack(funcName, parameter);
        }
        #endregion

        #region JS Call Unity
        public event Action<string> OnCallUnityEvent;
        public event Func<string, string> OnCallUnityBackEvent;

        public void CallUnity(string parameter)
        {
            OnCallUnityEvent?.Invoke(parameter);
        }

        public void CallUnityBack(string parameter)
        {
            var funcName = JsonUtility.FromJson<Parameter>(parameter).callback;
            var result = OnCallUnityBackEvent?.Invoke(parameter);
            JSLib.CallFunc(funcName, result);
        }

        private struct Parameter { public string callback; }
        #endregion
    }
}