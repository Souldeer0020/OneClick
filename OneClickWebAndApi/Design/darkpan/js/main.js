(function ($) {
    "use strict";

    // Spinner
    var spinner = function () {
        setTimeout(function () {
            if ($('#spinner').length > 0) {
                $('#spinner').removeClass('show');
            }
        }, 1);
    };
    spinner();

    // Back to top button
    $(window).scroll(function () {
        if ($(this).scrollTop() > 300) {
            $('.back-to-top').fadeIn('slow');
        } else {
            $('.back-to-top').fadeOut('slow');
        }
    });
    $('.back-to-top').click(function () {
        $('html, body').animate({scrollTop: 0}, 1500, 'easeInOutExpo');
        return false;
    });


    $(document).ready(function () {
        if (window.innerWidth <= 576) {
            $('.sidebar, .content').removeClass("open");
        } else {
            $('.sidebar, .content').addClass("open");
        }

        $('.sidebar-toggler').click(function () {
            $('.sidebar, .content').toggleClass("open");
            return false;
        });
    });


    $('.pg-bar').waypoint(function () {
        $('.progress .progress-bar').each(function () {
            $(this).css("width", $(this).attr("aria-valuenow") + '%');
        });
    }, {offset: '80%'});


    // Chart Global Color
    Chart.defaults.color = "#6C7293";
    Chart.defaults.borderColor = "#000000";


    // maxLength of phoneNo
    //mobile
    $(document).ready(function () {
        // Append the span element for each phone input 
        $('.mobileNumberInput').each(function () {

        // show message using uniCode
            $(this).after('<span class="message">\u0631\u0642\u0645 \u0627\u0644\u0645\u062D\u0645\u0648\u0644 \u0644\u0627 \u064A\u0642\u0644 \u0639\u0646 11 \u0631\u0642\u0645</span>');
        });

        // Add event listener for input event
        $('.mobileNumberInput').on('input', function () {
            const maxLength = 11;
            const inputVal = $(this).val().toString();
            const messageElem = $(this).next('.message');

            if (inputVal.length > maxLength) {
                $(this).val(inputVal.slice(0, maxLength));
                messageElem.hide();
            } else if (inputVal.length < maxLength) {
                messageElem.show();
            } else {
                messageElem.hide();
            }
        });
    });



    
})(jQuery);

