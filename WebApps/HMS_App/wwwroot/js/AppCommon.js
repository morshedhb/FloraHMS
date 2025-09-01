function getBrowserTabId() {
	var tabId = sessionStorage.getItem("tabId");
	//if (!tabId || (tabId !== sessionStorage.getItem("tabClosed"))) {
	//	tabId = Math.random().toString(36).substr(2) + Date.now().toString(36).substr(5);
	//	sessionStorage.setItem("tabId", tabId);
	//}
	//sessionStorage.removeItem("tabClosed");
	//window.addEventListener("unload", function () {
	//	sessionStorage.setItem("tabClosed", tabId);
	//});

	return tabId;
}

function get_browser() {
    var ua = navigator.userAgent, tem, M = ua.match(/(opera|chrome|safari|firefox|msie|trident(?=\/))\/?\s*(\d+)/i) || [];
    if (/trident/i.test(M[1])) {
        tem = /\brv[ :]+(\d+)/g.exec(ua) || [];
        return { name: 'IE', version: (tem[1] || '') };
    }
    if (M[1] === 'Chrome') {
        tem = ua.match(/\bOPR|Edge\/(\d+)/)
        if (tem != null) { return { name: 'Opera', version: tem[1] }; }
    }
    M = M[2] ? [M[1], M[2]] : [navigator.appName, navigator.appVersion, '-?'];
    if ((tem = ua.match(/version\/(\d+)/i)) != null) { M.splice(1, 1, tem[1]); }
    return {
        name: M[0],
        version: M[1]
    };
}

function getWindowSize() {
    return {
        width: window.innerWidth,
        height: window.innerHeight
    };
}



/* Finger Device Integration */
function getDevice() {
    var selectedDevice = document.getElementById("cmbdevice").value;
    return selectedDevice;
}

function getFingerCapture() {
    var e = document.getElementById("cmbdevice");
    var value = e.value;

    var url = value === "F"
        ? "http://localhost:8865/FingerService.svc/api/CaptureEnroll/1"
        : "http://localhost:8866/FingerService.svc/api/CaptureEnrollNTZ/1";

    var xmlHttp = new XMLHttpRequest();

    xmlHttp.onreadystatechange = function () {

        if (xmlHttp.readyState == 4) {

            document.getElementById('txtFingerData').value = xmlHttp.responseText.substring(1, xmlHttp.responseText.length - 1).replace(/\\\/|\/\\/g, "/");
            document.getElementById('txtResult').value = xmlHttp.responseText.substring(1, xmlHttp.responseText.length - 1).replace(/\\\/|\/\\/g, "/");
            const imgstring = "data:image/bmp;base64, " + xmlHttp.responseText.substring(1, xmlHttp.responseText.length - 1).replace(/\\\/|\/\\/g, "/");

            document.getElementById('imagefinger').src = imgstring;
        }
    }
    xmlHttp.open("GET", url, true);
    xmlHttp.send();
}

function getFingerData() {
    var fingerData = document.getElementById("txtFingerData").value;
    return fingerData;
}

function fingerImageClearData() {
    // Clear image source
    var imageElement = document.getElementById("imagefinger");
    imageElement.src = ""; // Clear the image source
}

function showAlert(message) {
    alert(message);
}
