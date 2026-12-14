using System.Security.Cryptography;
using System.Text;

namespace PrathamNidhi.Utils.Security;

/// <summary>AES-256-GCM encryption/decryption for E2EE P2P SyncQueue packets.</summary>
public static class SyncCryptoHelper
{
    private const int NonceSize = 12;
    private const int TagSize = 16;

    public static byte[] EncryptUtf8(string plainText, byte[] key32)
    {
        ArgumentException.ThrowIfNullOrEmpty(plainText);
        if (key32.Length != 32) { throw new ArgumentException("AES-256 key must be 32 bytes.", nameof(key32)); }

        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] cipher = new byte[plainBytes.Length];
        byte[] tag = new byte[TagSize];

        using AesGcm aes = new(key32, TagSize);
        aes.Encrypt(nonce, plainBytes, cipher, tag);

        byte[] output = new byte[NonceSize + TagSize + cipher.Length];
        Buffer.BlockCopy(nonce, 0, output, 0, NonceSize);
        Buffer.BlockCopy(tag, 0, output, NonceSize, TagSize);
        Buffer.BlockCopy(cipher, 0, output, NonceSize + TagSize, cipher.Length);
        return output;
    }

    public static string DecryptUtf8(byte[] packet, byte[] key32)
    {
        if (packet.Length < NonceSize + TagSize) { throw new ArgumentException("Invalid E2EE packet.", nameof(packet)); }
        if (key32.Length != 32) { throw new ArgumentException("AES-256 key must be 32 bytes.", nameof(key32)); }

        byte[] nonce = packet[..NonceSize];
        byte[] tag = packet[NonceSize..(NonceSize + TagSize)];
        byte[] cipher = packet[(NonceSize + TagSize)..];
        byte[] plain = new byte[cipher.Length];

        using AesGcm aes = new(key32, TagSize);
        aes.Decrypt(nonce, cipher, tag, plain);
        return Encoding.UTF8.GetString(plain);
    }
}
