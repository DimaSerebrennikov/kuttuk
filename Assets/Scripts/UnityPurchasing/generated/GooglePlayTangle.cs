// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("retl8qAR+n2/jsNQtl4jvIcbdRn2RMfk9svAz+xAjkAxy8fHx8PGxbZmSkc/ul165Q8gCELpK0swDEb8uGJ3L93mTQZ0BptCdWgv/GQrnE5Ex8nG9kTHzMREx8fGfnAfIpXg5WjMocjv/bqXroEA+MNoiZ6ZwGVTo780vuVMR8haRuYRVowe8E8ZbisK0QcpRlDkK8C6NhT14hjfhMmTFZHNzKzf36bvxMeIo5FMaXh2J1lvkHLgTpefDR/3zsE7pQGcZ4r+uzyfHrRh8R203EAcv0Ut7auqcercQOjPLJET9tqcbHIYDB0PGu+/OS2HFUiGvkHlXhoYop5D4PbiW4fnF4EYGvTK0JFx2GAKMMVrRpoK+TvkS9uRec08AQ0BHcTFx8bH");
        private static int[] order = new int[] { 2,2,10,6,10,12,13,8,13,13,12,11,12,13,14 };
        private static int key = 198;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
