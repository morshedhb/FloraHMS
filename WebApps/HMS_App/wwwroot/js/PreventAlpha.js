/*
window.preventEKey = function () {
    document.querySelectorAll('input[inputmode=decimal]').forEach(function (inputElement) {
        inputElement.addEventListener('input', function (event) {
            let value = this.value;
            value = value.replace(/[^\d.]/g, '');
            const decimalPoints = (value.match(/\./g) || []).length;
            if (decimalPoints > 1) {
                const parts = value.split('.');
                value = parts[0] + '.' + parts.slice(1).join('');
            }
            if (value.includes('.')) {
                const parts = value.split('.');
                value = parts[0] + '.' + parts[1].slice(0, 2);
            }
            value = value.slice(0, 14);
            this.value = value;
        });

        inputElement.addEventListener('keydown', function (event) {
            if (event.key === 'e' || event.key === 'E' || event.key === '-') {
                event.preventDefault();
            }
        });
    });
};
*/
window.preventEKey = function () {

    document.querySelectorAll('input[inputmode=decimal]').forEach(function (inputElement) {
        inputElement.addEventListener('input', function (event) {
            let value = this.value;
            value = value.replace(/[^\d.]/g, '');
            const decimalPoints = (value.match(/\./g) || []).length;
            if (decimalPoints > 1) {
                const parts = value.split('.');
                value = parts[0] + '.' + parts.slice(1).join('');
            }
            if (value.includes('.')) {
                const parts = value.split('.');
                value = parts[0] + '.' + parts[1].slice(0, 2);
            }
            value = value.slice(0, 14);
            this.value = value;
        });

        inputElement.addEventListener('blur', function (event) {
            let value = this.value;

            if (value === '') {
                return; 
            }

            if (!value.includes('.')) {
                value += '.00';
            } else {
                const parts = value.split('.');
                value = parts[0] + '.' + (parts[1] + '00').slice(0, 2);
            }

            value = value.slice(0, 14);

            this.value = value;
        });

        inputElement.addEventListener('keydown', function (event) {
            if (event.key === 'e' || event.key === 'E' || event.key === '-') {
                event.preventDefault();
            }
        });
    });
};

//function enforceMaxLength(event) {
//    const input = event.target;
//    const maxLength = input.getAttribute('maxlength');
//    if (input.value.length > maxLength) {
//        input.value = input.value.slice(0, maxLength);
//    }
//}

/*
            window.preventEKey = function () {
    document.querySelectorAll('input[inputmode=decimal]').forEach(function (inputElement) {
        const maxLength = parseInt(inputElement.getAttribute('maxlength')) || 14;
        const maxDecimalPlaces = parseInt(inputElement.getAttribute('data-decimal-places')) || 2;

        inputElement.addEventListener('input', function (event) {
            let value = this.value;
            
            // Remove non-digit and non-decimal characters
            value = value.replace(/[^\d.]/g, '');
            
            // Ensure only one decimal point
            const parts = value.split('.');
            value = parts[0] + (parts.length > 1 ? '.' + parts.slice(1).join('') : '');
            
            // Limit decimal places
            if (value.includes('.')) {
                const [integer, fraction] = value.split('.');
                value = integer + '.' + fraction.slice(0, maxDecimalPlaces);
            }
            
            // Enforce max length
            value = value.slice(0, maxLength);
            
            // Update input value
            this.value = value;
        });

        inputElement.addEventListener('keydown', function (event) {
            if (event.key === 'e' || event.key === 'E' || event.key === '-') {
                event.preventDefault();
            }
        });
    });
};
*/