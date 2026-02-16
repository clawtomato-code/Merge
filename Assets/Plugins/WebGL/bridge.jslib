mergeInto(LibraryManager.library, {
    RequestAchievementsFromWebsite: function() {
        console.log('[Bridge] -> RequestAchievementsFromWebsite');
        window.parent.postMessage({ type: 'requestAchievements' }, '*');
    },
    RequestScoreFromWebsite: function() {
        console.log('[Bridge] -> RequestScoreFromWebsite');
        window.parent.postMessage({ type: 'requestScore' }, '*');
    },
    PostScoreToWebsite: function(score) {
        console.log('[Bridge] -> PostScoreToWebsite, score:', score);
        window.parent.postMessage({ type: 'postScore', score: score }, '*');
    },
    JS_LoadProgress: function() {
        var val = localStorage.getItem("bestScore");
        var result = val ? parseInt(val) : 0;
        console.log('[Bridge] -> JS_LoadProgress, result:', result);
        return result;
    },
    JS_SaveProgress: function(record) {
        console.log('[Bridge] -> JS_SaveProgress, record:', record);
        localStorage.setItem("bestScore", record);
    }
});
