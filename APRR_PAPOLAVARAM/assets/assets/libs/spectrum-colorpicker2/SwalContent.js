function Message(title, msg, type) {
    Swal.fire(
                 {
                     title: title,
                     text: msg,
                     icon: type,

                 }
             )
};