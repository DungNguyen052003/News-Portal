// Xử lý hiệu ứng cho sidebar trên thiết bị di động
document.addEventListener('DOMContentLoaded', function () {
    const sidebarToggle = document.getElementById('sidebarToggle');
    if (sidebarToggle) {
        sidebarToggle.addEventListener('click', function () {
            document.querySelector('.sidebar').classList.toggle('show');
        });
    }

    // Xử lý hiển thị thông báo
    const alerts = document.querySelectorAll('.alert:not(.alert-permanent)');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            if (alert && alert.parentNode) {
                alert.classList.add('fade');
                setTimeout(() => {
                    if (alert.parentNode) {
                        alert.parentNode.removeChild(alert);
                    }
                }, 500);
            }
        }, 5000);
    });

    // Xử lý form tìm kiếm nâng cao
    const advancedSearchToggle = document.getElementById('advancedSearchToggle');
    if (advancedSearchToggle) {
        advancedSearchToggle.addEventListener('click', function () {
            document.getElementById('advancedSearch').classList.toggle('d-none');
        });
    }

    // Xử lý chọn nhiều thẻ
    const tagCheckboxes = document.querySelectorAll('input[name="tagIds"]');
    if (tagCheckboxes.length > 0) {
        // Lấy các thẻ đã chọn từ URL
        const urlParams = new URLSearchParams(window.location.search);
        const selectedTags = urlParams.getAll('tagIds');

        // Đánh dấu các thẻ đã chọn
        tagCheckboxes.forEach(function (checkbox) {
            if (selectedTags.includes(checkbox.value)) {
                checkbox.checked = true;
            }
        });
    }

    // Xử lý đăng nhập với Google
    function handleGoogleLogin(response) {
        if (response && response.credential) {
            const idToken = response.credential;
            const returnUrl = new URLSearchParams(window.location.search).get('returnUrl') || '/';
            
            // Lấy token chống giả mạo từ form
            const tokenElement = document.querySelector('input[name="__RequestVerificationToken"]');
            const token = tokenElement ? tokenElement.value : '';
            
            // Gửi token ID đến server
            fetch('/Account/Login?handler=GoogleLogin', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token
                },
                body: JSON.stringify(idToken)
            })
            .then(response => {
                if (response.ok) {
                    window.location.href = returnUrl;
                } else {
                    console.error('Đăng nhập với Google không thành công');
                    alert('Đăng nhập với Google không thành công');
                }
            })
            .catch(error => {
                console.error('Error:', error);
                alert('Đã xảy ra lỗi khi đăng nhập với Google');
            });
        }
    }

    // Khởi tạo đăng nhập Google nếu có
    if (typeof google !== 'undefined' && google.accounts) {
        const googleClientId = document.getElementById('googleClientId')?.value;
        if (googleClientId) {
            google.accounts.id.initialize({
                client_id: googleClientId,
                callback: handleGoogleLogin
            });
            
            const googleSignInButton = document.getElementById('googleSignInButton');
            if (googleSignInButton) {
                google.accounts.id.renderButton(
                    googleSignInButton,
                    { theme: "outline", size: "large", width: "100%", text: "signin_with", shape: "rectangular", logo_alignment: "center" }
                );
                google.accounts.id.prompt(); // Hiển thị One-tap sign-in nếu có thể
            }
        }
    }
}); 