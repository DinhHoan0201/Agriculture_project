document.addEventListener("DOMContentLoaded", function () {
    const range = document.getElementById("priceRange");
    const valueText = document.getElementById("priceValue");
    const applyBtn = document.getElementById("applyBtn");
    
    function update() {
        const val = range.value;
        const min = range.min;
        const max = range.max;
        valueText.innerText = `${min}VND – ${val}VND`;
    }
    update(); 
    range.addEventListener("input", update);
    applyBtn.addEventListener("click", function () {
        const val = range.value;
        console.log("Gia dc chon : " ,val);
        window.location.href= `/Product/Index?maxPrice=${val}`;
    });
});
//filterbyname
document.addEventListener("DOMContentLoaded", function () {
    const categoryFilter = document.getElementById("categoryFilter");
    console.log("categoryFilter:", categoryFilter);
        if (categoryFilter) {
            categoryFilter.addEventListener("change", function () {
                const selectedCategory = categoryFilter.value;
                console.log("selectedCategory:", selectedCategory);
                let url = `/Product/Index?`;
                if (selectedCategory) {
                    url += `category=${encodeURIComponent(selectedCategory)}&`;
                }
                console.log("Redirecting to:", url);
                window.location.href = url;
            });
        }
})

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



