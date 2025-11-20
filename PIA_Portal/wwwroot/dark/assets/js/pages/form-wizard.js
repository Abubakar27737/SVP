$(document).ready(function() {
    var $validator = $("#wizardForm").validate({
        rules: {
            exampleInputName: {
                required: true
            },
            exampleInputName2: {
                required: true
		    },
		    exampleInputEmail: {
                required: true,
                email: true
		    },
		    exampleInputPassword1: {
                required: true
		    },
		    exampleInputPassword2: {
                required: true,
                equalTo: '#exampleInputPassword1'
		    },
		    exampleInputProductName: {
                required: true
		    },
		    exampleInputProductId: {
                required: true
		    },
		    exampleInputQuantity: {
                required: true
            },
		    exampleInputCard: {
                required: true,
                number: true
		    },
		    exampleInputSecurity: {
                required: true,
                number: true
		    },
		    exampleInputHolder: {
                required: true
            },
		    exampleInputExpiration: {
                required: true,
                date: true
            },
		    exampleInputCsv: {
                required: true,
                number: true
            }
        }
    });
 
    $('#rootwizard').bootstrapWizard({
        'tabClass': 'nav nav-tabs',
        onTabShow: function(tab, navigation, index) {
            var $total = navigation.find('li').length;
            var $current = index+1;
            var $percent = ($current/$total) * 100;
            $('#rootwizard').find('.progress-bar').css({width:$percent+'%'});
        },
        'onNext': function(tab, navigation, index) {
            var $valid = $("#wizardForm").valid();
            if(!$valid) {
                $validator.focusInvalid();
                return false;
            }
        },
        'onTabClick': function(tab, navigation, index) {
            var $valid = $("#wizardForm").valid();
            if(!$valid) {
                $validator.focusInvalid();
                return false;
            }
        },
    });
    
    $('.date-picker').datepicker({
        orientation: "top auto",
        autoclose: true
    });
});

function completeForm() {
    var $validator = $("#wizardForm").validate({
        rules: {
            "Product.Name": {
                required: true
            },
            "Product.Cost": {
                required: true
            },
            "ProductCategory": {
                required: true
            },
            "Product.Information": {
                required: true
            },
            "Product.Description": {
                required: true
            },
            "selectedPicture1": {
                required: true
            },
            "selectedPicture2": {
                required: true
            },
            "selectedPicture3": {
                required: true
            }
        }
    });

    $('#rootwizard').bootstrapWizard({
        'tabClass': 'nav nav-tabs',
        onTabShow: function (tab, navigation, index) {
            var $total = navigation.find('li').length;
            var $current = index + 1;
            var $percent = ($current / $total) * 100;
            $('#rootwizard').find('.progress-bar').css({ width: $percent + '%' });
        },
        'onNext': function (tab, navigation, index) {
            var $valid = $("#wizardForm").valid();
            if (!$valid) {
                $validator.focusInvalid();
                return false;
            }
        },
        'onTabClick': function (tab, navigation, index) {
            var $valid = $("#wizardForm").valid();
            if (!$valid) {
                $validator.focusInvalid();
                return false;
            }
        },
    });

    $('.date-picker').datepicker({
        orientation: "top auto",
        autoclose: true
    });
}