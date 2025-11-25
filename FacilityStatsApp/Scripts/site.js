// Facility Stats App - Custom JavaScript

$(document).ready(function () {
    // Initialize tooltips if Bootstrap 5 tooltips are used
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Auto-dismiss alerts after 5 seconds
    $('.alert').not('.alert-permanent').delay(5000).fadeOut('slow');

    // Table row click to highlight
    $('.table-hover tbody tr').click(function () {
        $(this).toggleClass('table-active');
    });

    // Format numbers with commas
    function formatNumber(num) {
        return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
    }

    // Date picker helper - set max date to today
    $('input[type="date"]').attr('max', new Date().toISOString().split('T')[0]);

    // Print functionality
    $('.btn-print').click(function () {
        window.print();
    });

    // Export to CSV functionality (if needed in future)
    function exportTableToCSV(filename) {
        var csv = [];
        var rows = document.querySelectorAll("table tr");

        for (var i = 0; i < rows.length; i++) {
            var row = [], cols = rows[i].querySelectorAll("td, th");

            for (var j = 0; j < cols.length; j++) {
                row.push(cols[j].innerText);
            }

            csv.push(row.join(","));
        }

        // Download CSV
        var csvFile = new Blob([csv.join("\n")], { type: "text/csv" });
        var downloadLink = document.createElement("a");
        downloadLink.download = filename;
        downloadLink.href = window.URL.createObjectURL(csvFile);
        downloadLink.style.display = "none";
        document.body.appendChild(downloadLink);
        downloadLink.click();
    }

    // Attach export functionality to buttons with class .btn-export
    $('.btn-export').click(function () {
        var filename = 'facility_stats_' + new Date().toISOString().slice(0, 10) + '.csv';
        exportTableToCSV(filename);
    });

    // Smooth scroll to top
    $('.scroll-to-top').click(function () {
        $('html, body').animate({ scrollTop: 0 }, 'slow');
        return false;
    });

    // Form validation feedback
    $('form').submit(function () {
        var isValid = true;
        $(this).find('input[required], select[required]').each(function () {
            if ($(this).val() === '') {
                isValid = false;
                $(this).addClass('is-invalid');
            } else {
                $(this).removeClass('is-invalid');
            }
        });
        return isValid;
    });

    // Clear invalid state on input
    $('input, select').on('input change', function () {
        $(this).removeClass('is-invalid');
    });
});

// API Health Check (optional - can be called from console)
function checkApiHealth() {
    $.ajax({
        url: '/api/health',
        method: 'GET',
        success: function (response) {
            console.log('API Health Check:', response);
            return response;
        },
        error: function (xhr, status, error) {
            console.error('API Health Check Failed:', error);
            return null;
        }
    });
}
