/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  JSLib.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  04/17/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System.Runtime.InteropServices;

namespace MGS.JSLib
{
    /// <summary>
    /// Library of Javascript.
    /// </summary>
    public sealed class JSLib
    {
        /// <summary>
        /// Call Javascript function.
        /// </summary>
        /// <param name="funcName">Name of function.</param>
        /// <param name="parameter">Parameter of function.</param>
        [DllImport("__Internal")]
        public static extern void CallFunc(string funcName, string parameter);

        /// <summary>
        /// Call Javascript function and return result.
        /// </summary>
        /// <param name="funcName">Name of function.</param>
        /// <param name="parameter">Parameter of function.</param>
        /// <returns>Result of function.</returns>
        [DllImport("__Internal")]
        public static extern string CallFuncBack(string funcName, string parameter);
    }
}