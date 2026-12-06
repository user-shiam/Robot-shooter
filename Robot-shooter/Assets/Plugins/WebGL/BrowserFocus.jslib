mergeInto(LibraryManager.library, {
  RobotShooter_PageInactive: function () {
    return document.hidden || !document.hasFocus() ? 1 : 0;
  }
});
