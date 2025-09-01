window.siteFunction={
    InitDatePickerwithSelect: function (element, formatDate, minDate, maxDate) {
        //console.log(formatDate);
        $(element).datepicker('destroy');

        $(element).datepicker({
            showOtherMonths: true,
            selectOtherMonths: true,
            changeMonth: true,
            changeYear: true,
            dateFormat: formatDate,
            minDate: minDate == null ? null : new Date(minDate),
            maxDate: maxDate == null ? null : new Date(maxDate),
            onSelect: function (date) {
                var myElement = $(this)[0];
                var event = new Event('change');
                myElement.dispatchEvent(event);
            }
        });
    },

    SetMinMaxDate: function (element, minDate, maxDate) {
        var min = minDate == null ? null : new Date(minDate);
        var max = maxDate == null ? null : new Date(maxDate);
        $(element).datepicker('option', 'minDate', min);
        $(element).datepicker('option', 'maxDate', max);
    }

}

window.initializeDatepicker = function (dotNetHelper) {
        $("#datepicker").datepicker({
            inline: true,
            onSelect: function (dateText) {
                if (dotNetHelper) {
                    dotNetHelper.invokeMethodAsync('OnDateSelected', dateText);
                }
            }

        });
    var initialDate = $('#datepicker').datepicker('getDate');
    if (initialDate && dotNetHelper) {
        // Format as yyyy-MM-dd
        var formatted = $.datepicker.formatDate('yy-mm-dd', initialDate);
        dotNetHelper.invokeMethodAsync('OnDateSelected', formatted);
    }
};

//window.getDatepickerValue = function () {
//    return window.selectedDateFromPicker || null;
//};