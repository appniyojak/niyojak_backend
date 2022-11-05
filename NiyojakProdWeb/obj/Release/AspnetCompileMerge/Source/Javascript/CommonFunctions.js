function IsValidDate(dateValue) {

    //date = document.getElementById('txtDate').value.split('/');
    date = dateValue.split('/');

    Day = date[0];
    Mn = date[1];
    Yr = date[2];

    var DateVal = Mn + "/" + Day + "/" + Yr;
    var dt = new Date(DateVal);

    if (dt.getDate() != Day || Day.length < 2) {
        //alert('Invalid Date');
        return (false);
    }
    else if (dt.getMonth() != Mn - 1 || Mn.length < 2) {
        //this is for the purpose JavaScript starts the month from 0
        //alert('Invalid Date');
        return (false);
    }
    else if (dt.getFullYear() != Yr || Yr.length < 4) {
        //alert('Invalid Date');
        return (false);
    }

    return (true);
}

function display(obj1, obj2) {
    var mySelect = document.getElementById(obj1);
    document.getElementById(obj2).innerHTML = '';

    for (var i = 0; i < mySelect.options.length; i++) {
        if (mySelect.options[i].selected) {
            if (document.getElementById(obj2).innerHTML == '') {
                document.getElementById(obj2).innerHTML = mySelect.options[i].text;
            }
            else {
                document.getElementById(obj2).innerHTML = document.getElementById(obj2).innerHTML + ', ' + mySelect.options[i].text;
            }
        }
    }
}

// Changing Date 'dd-mm-yyyy' to 'yyyy-mm-dd'
function DateFormatStringYYYYMMDD(Date) {
    var mydate = Date;
    var DD = mydate.substring(0, 2);
    var MM = mydate.substring(3, 5);
    var YYYY = mydate.substring(6, 10);
    var newDate = YYYY + '-' + MM + '-' + DD;
    if (newDate == "--") {
        newDate = "";
    }
    return newDate;
}

// Changing Date 'yyyy-mm-dd' to 'dd-mm-yyyy'
function DateFormatStringDDMMYYYY(Date) {
    var mydate = Date;
    var DD = mydate.substring(8, 10);
    var MM = mydate.substring(5, 7);
    var YYYY = mydate.substring(0, 4);
    var newDate = DD + '/' + MM + '/' + YYYY;
    if (newDate == "//") {
        newDate = "";
    }
    return newDate;
}

function validateFreeEmail(email) {

    var reg = /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/
    if (reg.test(email)) {
        var reg1 = /^([\w-\.]+@(?!gmail.com)(?!yahoo.com)(?!yahoo.co.in)(?!hotmail.com)(?!rediff.com)(?!rediffmail.com)(?!outlook.com)(?!veenaworld.com)([\w-]+\.)+[\w-]{2,4})?$/
        if (reg1.test(email)) {
            return 1; // For Showing Invalid Domain Name
        }
        else {
            return 0; // For Showing Valid Domain Name
        }
    }
    else {
        return 2; // For Showing Invalid Email Address
    }
}

function days_between_TwoDates(date1, date2) {

    // The number of milliseconds in one day
    var ONE_DAY = 1000 * 60 * 60 * 24

    // Convert both dates to milliseconds        
    var date1_ms = new Date(date1).getTime()
    var date2_ms = new Date(date2).getTime()

    // Calculate the difference in milliseconds
    var difference_ms = Math.abs(date1_ms - date2_ms)

    // Convert back to days and return
    return Math.round(difference_ms / ONE_DAY)

}

function monToMM(mon) {
    var mm = '';
    switch(mon.toLowerCase()){
        case 'jan':
            mm = '01';
            break;
        case 'feb':
            mm = '02';
            break;
        case 'mar':
            mm = '03';
            break;
        case 'apr':
            mm = '04';
            break;
        case 'may':
            mm = '05';
            break;
        case 'jun':
            mm = '06';
            break;
        case 'jul':
            mm = '07';
            break;
        case 'aug':
            mm = '08';
            break;
        case 'sep':
            mm = '09';
            break;
        case 'oct':
            mm = '10';
            break;
        case 'nov':
            mm = '11';
            break;
        case 'dec':
            mm = '12';
            break;            
    }
    return mm;
}

function escapeJSONString(oldStr) {
    return oldStr.replace(/\\n/g, "\\n")
                .replace(/\\'/g, "\\'")
                .replace(/\\"/g, '\\"')
                .replace(/\\&/g, "\\&")
                .replace(/\\r/g, "\\r")
                .replace(/\\t/g, "\\t")
                .replace(/\\b/g, "\\b")
                .replace(/\\f/g, "\\f")
                .replace(/\\/g, "\\\\");    
}

function checkIsNumber(evt, element) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if ((charCode != 46 || $(element).val().indexOf('.') != -1) && (charCode < 48 || charCode > 57)) // “.” CHECK DOT, AND ONLY ONE.
        return false; 
    return true;
}

function allowDecimalPlaces(element, precision) {
    var num = $(element).val().split('.');
    var full = num.shift();
    var dec = num.pop();
    if (dec != undefined && dec.length > precision) {
        $(element).val(full + '.' + dec.slice(0, precision));
    }
}