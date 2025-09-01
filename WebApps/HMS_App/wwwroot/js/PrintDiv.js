function printDiv() {

    var divContents = document.getElementById("PrintDiv").innerHTML;
    var a = window.open('', '', 'height=500, width=500');
    a.document.write('<html>');
    a.document.write('<body > <br>');

    a.document.write(divContents);
    a.document.write('</body></html>');
    a.document.close();
    a.print();
}

function printScreeningDiv() {

    var ScriningDiv = document.getElementById("PrintScreeningDetailDiv").innerHTML;
    var aa = window.open('', '', 'height=500, width=500');
    aa.document.write('<html>');
    aa.document.write('<head><link rel="stylesheet" href="../css/bootstrap_min_4_5.css" type="text/css" /></head>');
    aa.document.write('<body > <br>');

    aa.document.write(ScriningDiv);
    aa.document.write('</body></html>');
    aa.document.close();
    aa.print();
}
//Sharif
function printVoucherDiv(value) {
    //alert('Test');
    var divContents = value.outerHTML;
    var a = window.open('', '', 'height=500, width=500');
    a.document.write('<html>');
    a.document.write('<head>');
    a.document.write('<body > <br>');
    a.document.write(divContents);
    a.document.write('</body></html>');
    a.document.close();
    a.print();
}

function printPODiv(value) {
    //alert('Test');
    var divContents = value.outerHTML;
    var a = window.open('', '', 'height=252, width=756');
    a.document.write('<html>');
    a.document.write('<head>');
    a.document.write('<body > <br>');
    a.document.write(divContents);
    a.document.write('</body></html>');
    a.document.close();
    a.print();
}


