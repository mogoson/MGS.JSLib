/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  JSHandlerSample.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  04/17/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using UnityEngine;
using UnityEngine.UI;

namespace MGS.JSLib.Sample
{
    public class JSHandlerSample : MonoBehaviour
    {
        public JSHandler jsHandler;

        [Space]
        public InputField inputField;
        public Button btnCallJS;
        public Button btnCallJSBack;
        public Text text;

        private void Awake()
        {
            //JS call Unity.
            jsHandler.OnCallUnityEvent += param =>
            {
                Debug.Log($"Unity receive: {param}");
                text.text = param;
            };
            jsHandler.OnCallUnityBackEvent += param =>
            {
                Debug.Log($"Unity receive: {param}");
                text.text = param;
                return "Unity return text.";
            };

            //Unity call JS.
            btnCallJS.onClick.AddListener(() => jsHandler.CallJS(inputField.text));
            btnCallJSBack.onClick.AddListener(() => text.text = jsHandler.CallJSBack(inputField.text));
        }
    }
}