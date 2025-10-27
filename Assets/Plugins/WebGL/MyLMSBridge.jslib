mergeInto(LibraryManager.library, {

    // This file creates a "mock" LMS API that prints to the browser console.
    // It demonstrates the *architecture* of a SCORM/xAPI bridge.

    JS_InitializeLMS: function () {
        console.log("LMS BRIDGE: Initializing...");
       
        console.log("LMS BRIDGE: Initialized (Mock).");
    },

    JS_SetCourseCompleted: function () {
        console.log("LMS BRIDGE: Setting course status to 'completed'.");        
    },

    JS_SetProgress: function (progress) {
        // 'progress' is a float (0.0 to 1.0) passed from C#
        var percent = progress * 100;
        console.log("LMS BRIDGE: Setting progress to " + percent + "%");        
    },

    JS_SetScore: function (raw, min, max) {
        console.log("LMS BRIDGE: Setting score. Raw: " + raw + ", Min: " + min + ", Max: " + max);
        
    }
});