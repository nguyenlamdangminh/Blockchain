//window.setTimeout(function () {
//    $(".alert").fadeTo(500, 0).slideUp(500, function () {
//        $(this).remove();
//    });
//}, 3000);
// Biểu đồ tròn sử dụng Chart.js
const ctx1 = document.getElementById('pieChart1').getContext('2d');
const pieChart1 = new Chart(ctx1, {
    type: 'pie',
    data: {
        labels: ['Bộ phận kỹ thuật', 'Bộ phận hành chính'],
        datasets: [{
            data: [60, 40],
            backgroundColor: ['#007bff', '#28a745']
        }]
    },
    options: {
        responsive: true,
        maintainAspectRatio: false
    }
});

const ctx2 = document.getElementById('pieChart2').getContext('2d');
const pieChart2 = new Chart(ctx2, {
    type: 'pie',
    data: {
        labels: ['QA-QC', 'Chí Huy Trưng'],
        datasets: [{
            data: [70, 30],
            backgroundColor: ['#6f42c1', '#dc3545']
        }]
    },
    options: {
        responsive: true,
        maintainAspectRatio: false
    }
});
