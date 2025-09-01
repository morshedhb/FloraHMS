
$(document).on('mouseover', '.img-zoom', function () {
    //alert('Test');
    $(this).css("cursor", "pointer");
    $(this).animate({ width: "500px" }, 'slow');
});
function PrintSlip(controlId) {
    var panel = $('#' + controlId);
    var printWindow = window.open('', '', 'height=400,width=500');

    printWindow.document.write('<html><head><title>PRINT PAGE</title><style>'
        + 'p.serif {font- family: "Times New Roman", Times, serif;}' + 'p.sansserif {font-family: Arial, Helvetica, sans-serif;}'
        + 'div {margin-top: 0px; margin-bottom: 0px; margin-right: 0px; margin-left: 0px;}'
        + '</style></head><body>' + panel.innerHTML
        + '</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    return false;
}
function BlazorDownloadFile(filename, contentType, content) {
    // Blazor marshall byte[] to a base64 string, so we first need to convert the string (content) to a Uint8Array to create the File
    //const data = base64DecToArr(content);

    // Create the URL
    const file = new File([content], filename, { type: contentType });
    const exportUrl = URL.createObjectURL(file);

    // Create the <a> element and click on it
    const a = document.createElement("a");
    document.body.appendChild(a);
    a.href = exportUrl;
    a.download = filename;
    a.target = "_self";
    a.click();

    // We don't need to keep the url, let's release the memory
    // On Safari it seems you need to comment this line... (please let me know if you know why)
    URL.revokeObjectURL(exportUrl);
}

// Convert a base64 string to a Uint8Array. This is needed to create a blob object from the base64 string.
// The code comes from: https://developer.mozilla.org/fr/docs/Web/API/WindowBase64/D%C3%A9coder_encoder_en_base64
function b64ToUint6(nChr) {
    return nChr > 64 && nChr < 91 ? nChr - 65 : nChr > 96 && nChr < 123 ? nChr - 71 : nChr > 47 && nChr < 58 ? nChr + 4 : nChr === 43 ? 62 : nChr === 47 ? 63 : 0;
}

function base64DecToArr(sBase64, nBlocksSize) {
    var
        sB64Enc = sBase64.replace(/[^A-Za-z0-9\+\/]/g, ""),
        nInLen = sB64Enc.length,
        nOutLen = nBlocksSize ? Math.ceil((nInLen * 3 + 1 >> 2) / nBlocksSize) * nBlocksSize : nInLen * 3 + 1 >> 2,
        taBytes = new Uint8Array(nOutLen);

    for (var nMod3, nMod4, nUint24 = 0, nOutIdx = 0, nInIdx = 0; nInIdx < nInLen; nInIdx++) {
        nMod4 = nInIdx & 3;
        nUint24 |= b64ToUint6(sB64Enc.charCodeAt(nInIdx)) << 18 - 6 * nMod4;
        if (nMod4 === 3 || nInLen - nInIdx === 1) {
            for (nMod3 = 0; nMod3 < 3 && nOutIdx < nOutLen; nMod3++, nOutIdx++) {
                taBytes[nOutIdx] = nUint24 >>> (16 >>> nMod3 & 24) & 255;
            }
            nUint24 = 0;
        }
    }
    return taBytes;
}

function PrintSlip(controlId) {
    var panel = $('#' + controlId);
    var printWindow = window.open('', '', 'height=400,width=500');

    printWindow.document.write('<html><head><title>PRINT PAGE</title><style>'
        + 'p.serif {font- family: "Times New Roman", Times, serif;}' + 'p.sansserif {font-family: Arial, Helvetica, sans-serif;}'
        + 'div {margin-top: 0px; margin-bottom: 0px; margin-right: 0px; margin-left: 0px;}'
        + '</style></head><body>' + panel.innerHTML
        + '</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    return false;
}

function eventComponent(container, actionId, controlId) {
    var boton = container.querySelector('#' + actionId);
    var element = container.querySelector('#' + controlId);
    if (boton) {
        boton.addEventListener("click", (e) => {
            console.log("event fires");
            let button = e.target;
            button.innerHTML = "Hello";
            element.focus();
        });
    }
};

function focusInputComponent(container, elementId) {
    var element = container.querySelector('#' + elementId);
    element.focus();
    return false;
};

function visibleElementComponent(container, elementId, trueFalse) {
    //var element = container.querySelector('#' + elementId);
    if (trueFalse) {
        //element.style.display = 'block';
        $('#' + elementId).show();
    }
    else {
        //element.style.display = 'none';
        $('#' + elementId).hide();
    }
};

function readOnlyElementComponent(container, elementId, trueFalse) {
    if (trueFalse) {
        $('#' + elementId).readonly = true;;
    }
    else {
        $('#' + elementId).readonly = false;
    }
};

function enabledDisabledComponent(container, elementId, trueFalse) {
    var element = container.querySelector('#' + elementId);
    if (trueFalse) {
        element.disabled = false;
    }
    else {
        element.disabled = true;
    }
};

function innerTextChangeComponent(container, elementId, text) {
    var element = container.querySelector('#' + elementId);
    element.innerHTML = text;
    element.style.color = "red";
    element.title = text;
};

function ValidateEmail_1(container, elementId, inputText) {
    var mailformat = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;
    if (inputText.match(mailformat)) {
        return true;
    }
    else {
        var element = container.querySelector('#' + elementId);
        element.focus();
        return false;
    }
}

function validateEmail_2(container, elementId, email) {
    var element = container.querySelector('#' + elementId);
    const re = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    return re.test(String(email).toLowerCase());
}

function ValidateEmail_3(container, elementId, inputText) {
    var mailformat = /^w+([.-]?w+)*@w+([.-]?w+)*(.w{2,3})+$/;
    if (inputText.match(mailformat)) {
        return true;
    }
    else {
        var element = container.querySelector('#' + elementId);
        element.focus();
        return false;
    }
}

function ValidatePhoneNo(container, elementId, inputtxt) {
    var phoneno = /^\+?([0-9]{2})\)?[-. ]?([0-9]{4})[-. ]?([0-9]{4})$/;
    if (inputtxt.match(phoneno)) {
        return true;
    }
    else {
        var element = container.querySelector('#' + elementId);
        element.focus();
        return false;
    }
}

function addCommasToInteger(container, elementId, val) {
    var commas, decimals, wholeNumbers;
    decimals = val.indexOf('.') == -1 ? '' : val.replace(/^\d+(?=\.)/, '');
    wholeNumbers = val.replace(/(\.\d+)$/, '');
    commas = wholeNumbers.replace(/(\d)(?=(\d{3})+(?!\d))/g, '$1,');
    //return "" + commas + decimals;
    alert(amountInWard(val, "BDT", "", "Tk"));
    alert("" + commas + decimals);
};

function amountInWard(value, currCode, currName, subCurrencyName) {
    //debugger;
    var currencyName = (currName == "") ? currCode : currName;

    var fraction = Math.round(frac(value) * 100);
    var f_text = "";

    if (fraction > 0) {
        //f_text = "And " + convert_number(fraction) + " Paisa";
        f_text = " And " + convert_number(fraction) + " " + subCurrencyName + " ";
    }

    //return convert_number(value) + " TK. " + f_text + " Only";
    return convert_number(value) + " " + currencyName + f_text + " Only";
}

function frac(f) {
    return f % 1;
}

function convert_number(number) {
    if ((number < 0) || (number > 999999999999999)) {
        return "NUMBER OUT OF RANGE!";
    }
    var Gn = Math.floor(number / 10000000);  /* Crore */
    number -= Gn * 10000000;
    var kn = Math.floor(number / 100000);     /* lakhs */
    number -= kn * 100000;
    var Hn = Math.floor(number / 1000);      /* thousand */
    number -= Hn * 1000;
    var Dn = Math.floor(number / 100);       /* Tens (deca) */
    number = number % 100;               /* Ones */
    var tn = Math.floor(number / 10);
    var one = Math.floor(number % 10);
    var res = "";

    if (Gn > 0) {
        res += (convert_number(Gn) + " Crore");
    }
    if (kn > 0) {
        res += (((res == "") ? "" : " ") +
            convert_number(kn) + " Lakh");
    }
    if (Hn > 0) {
        res += (((res == "") ? "" : " ") +
            convert_number(Hn) + " Thousand");
    }

    if (Dn) {
        res += (((res == "") ? "" : " ") +
            convert_number(Dn) + " Hundred");
    }


    // var ones = Array("", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN");
    //var tens = Array("", "", "TWENTY", "THIRTY", "FOURTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY");
    var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen");
    var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety");
    if (tn > 0 || one > 0) {
        if (!(res == "")) {
            //res += " And ";
            res += " ";
        }
        if (tn < 2) {
            res += ones[tn * 10 + one];
        }
        else {

            res += tens[tn];
            if (one > 0) {
                res += ("-" + ones[one]);
            }
        }
    }

    if (res == "") {
        res = "Zero";
    }
    return res;
}


//Sharif_040524
function validateNumber(e) {
    const pattern = /^[0-9]$/;
    return pattern.test(e.key)
}



