// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Hide unnecessary external login/register sections from default Identity UI
$(document).ready(function () {
    $('h3').filter(function() {
        return $(this).text().trim() === 'Use another service to register.' || 
               $(this).text().trim() === 'Use another service to log in.';
    }).parent().parent().hide();
    
    // Also center the remaining form if it's in a col-md-4
    $('.col-md-4').css('margin', '0 auto');
});