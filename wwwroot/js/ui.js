document.addEventListener("DOMContentLoaded", function () {
    const range = document.getElementById("priceRange");
    const valueText = document.getElementById("priceValue");

    function update() {
        const val = range.value;
        const percent = ((val - range.min) / (range.max - range.min)) * 100;
        range.style.setProperty("--val", percent + "%");
        valueText.innerText = `$${val}`;
        console.log(val);
    }

    update(); // chạy khi load
    range.addEventListener("input", update);
});

//searchbox
$('#searchBox').typeahead({
    source: function (query, process) {
        const data = ["Apple", "Banana", "Carrot", "Garlic", "Grapes", "Lemon"];
        return process(data.filter(item => item.toLowerCase().includes(query.toLowerCase())));
        
    }
});

$('#searchNews').typeahead({
    source: function (query, process) {
        const newsData = ["Breaking News", "Daily Update", "Market Trends", "Tech News"];
        return process(newsData.filter(item => item.toLowerCase().includes(query.toLowerCase())));
    }
})
//cate
$(document).ready(function() {
    $('#categoryFilter').select2({
        placeholder: "Select categories",
        allowClear: true,
        width: '100%'
    });
});

