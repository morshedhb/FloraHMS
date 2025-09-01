
//function saveAsFile(fileName, byteBase64) {
//    //alert('nothing');

//    var link = document.createElement('a');
//    link.download = fileName;
//    //link.href = 'data:application/vnd.openxmlformats-pfficedocument.spreadsheetml.sheet;base64' + byteBase64;
//    link.href = "data:application/octet-stream;base64," + byteBase64;
//    document.body.appendChild(link);
//    link.click();
//    document.body.removeChild(link);
//}


function saveAsFile(filename, bytesBase64) {
    var link = document.createElement('a');
    link.download = filename;
    link.href = "data:application/octet-stream;base64," + bytesBase64;
    document.body.appendChild(link); // Needed for Firefox
    link.click();
    document.body.removeChild(link);
}