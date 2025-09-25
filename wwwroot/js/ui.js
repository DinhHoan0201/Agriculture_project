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
//contactform//
document.addEventListener("DOMContentLoaded", function () {
    const form = document.querySelector("#contact_form");

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        const nameInput = document.getElementById("name").value.trim();
        const emailInput = document.getElementById("email").value.trim();
        const phoneInput = document.getElementById("phone").value.trim();
        const messageInput = document.getElementById("message").value.trim();
        try {
            const formData = new FormData();
            formData.append("SupplierId", 24);
            formData.append("Name", nameInput);
            formData.append("Email", emailInput);
            formData.append("PhoneNumber", phoneInput);
            formData.append("Title", "Phản hồi khách hàng");
            formData.append("Detail", messageInput);
            formData.append("CreatedAt", new Date().toISOString());

            const response = await fetch("/Contact/Create", {
                method: "POST",
                body: formData
            });

            if (response.ok) {
                const result = await response.json();
                if (result.result === 1) {
                    Swal.fire("Thành công", "Cảm ơn bạn đã đóng góp ý kiến!", "success");
                    form.reset();
                } else {
                    Swal.fire("Lỗi", result.error?.message || "Không thể gửi liên hệ", "error");
                }
            } else {
                Swal.fire("Lỗi", "Kết nối thất bại", "error");
            }
        } catch (err) {
            Swal.fire("Lỗi", err.message, "error");
        }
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



