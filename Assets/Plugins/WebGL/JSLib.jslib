mergeInto(LibraryManager.library, {
    CallFunc: function(funcNamePtr, paramPtr) {
        var funcName = UTF8ToString(funcNamePtr);
        var param = UTF8ToString(paramPtr);
        var func = window[funcName];
        func(param);
    },
    CallFuncBack: function(funcNamePtr, paramPtr) {
        var funcName = UTF8ToString(funcNamePtr);
        var param = UTF8ToString(paramPtr);
        var func = window[funcName];
        var result = func(param);
        return allocateUTF8(String(result));
    }
});